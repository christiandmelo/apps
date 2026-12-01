using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>
/// Cria a subtarefa de defeito no Jira com os prints marcados. Todo o envio acontece nesta janela (progresso, resultado,
/// reenvio dos anexos pendentes). Campos obrigatórios que o Jira recusar são perguntados e a criação é tentada de novo.
/// </summary>
public sealed partial class DefeitoForm : FormTema
{
  private const int MaxTentativas = 3;
  private const string Titulo = "Registrar defeito";

  private readonly SessaoEvidencia _sessao;
  private readonly SessaoRepository _repo;
  private readonly ConfiguracaoApp _config;
  private readonly JiraClient _jira;
  private readonly RegistradorDefeito _registrador;
  private readonly string _projeto;
  private readonly string _tipo;

  private readonly ImageList _miniaturas = new() { ImageSize = new Size(128, 96), ColorDepth = ColorDepth.Depth32Bit };

  private readonly List<Evidencia> _evidencias;
  private readonly Dictionary<string, int> _indiceIcone = new();
  private readonly List<Bitmap> _bitmapsMiniatura = new();
  private readonly JsonObject _extras = new();
  private readonly JsonObject _paraLembrar = new();
  private IReadOnlyList<CampoMeta>? _meta;
  private DefeitoRegistrado? _defeito;
  private CancellationTokenSource? _cts;
  private bool _carregando;
  private bool _enviando;
  private bool _fecharAoTerminar;

  /// <param name="reenviar">Defeito já criado com anexos pendentes: a tela abre só para reenviá-los.</param>
  public DefeitoForm(SessaoEvidencia sessao, SessaoRepository repo, ConfiguracaoApp config, JiraClient jira, DefeitoRegistrado? reenviar = null)
  {
    InitializeComponent();
    _sessao = sessao;
    _repo = repo;
    _config = config;
    _jira = jira;
    _registrador = new RegistradorDefeito(jira, jira.UrlBase, repo, config.Jira);
    _projeto = RegistradorDefeito.ProjetoDe(sessao.JiraChave);
    _tipo = string.IsNullOrWhiteSpace(config.Jira.TipoSubtarefaDefeito) ? "Defeito (Sub-tarefa)" : config.Jira.TipoSubtarefaDefeito.Trim();
    _evidencias = sessao.Evidencias.OrderBy(e => e.Ordem).ToList();

    Text = $"{Titulo} — {sessao.Tarefa}";
    Icon = IconeApp.Obter();
    txtResumo.MaxLength = ModeloDefeito.LimiteResumo;
    // Enter nos campos de texto não pode criar o defeito: AcceptButton fica vazio de propósito

    chkDocx.Checked = config.Jira.AnexarDocumentoWord;
    _carregando = true;
    CarregarMiniaturas();
    var marcadas = ModeloDefeito.PreMarcadas(sessao).Select(e => e.Id).ToHashSet();
    foreach (var ev in _evidencias)
    {
      var item = new ListViewItem(RotuloItem(ev), _indiceIcone.TryGetValue(ev.Id, out var i) ? i : -1)
      {
        Tag = ev,
        Checked = marcadas.Contains(ev.Id),
        ToolTipText = string.IsNullOrWhiteSpace(ev.Legenda) ? ev.Etapa : $"{ev.Etapa}: {ev.Legenda}"
      };
      lstPrints.Items.Add(item);
    }
    lstPrints.LargeImageList = _miniaturas;
    txtResumo.Text = ModeloDefeito.Resumo(sessao);
    RestaurarModelo();
    _carregando = false;
    AtualizarContador();

    if (reenviar != null)
    {
      _defeito = reenviar;
      foreach (Control c in new Control[] { txtResumo, txtDescricao, lstPrints, chkDocx, btnRestaurar, btnMarcar, btnDesmarcar })
        c.Enabled = false;
      btnCriar.Enabled = false;
      MostrarResultado(reenviar, Array.Empty<FalhaAnexo>(), "");
    }
  }

  // ---------- eventos ----------

  private void txtResumo_TextChanged(object? sender, EventArgs e) => AtualizarContador();
  private void btnRestaurar_Click(object? sender, EventArgs e) => RestaurarModelo();
  private void btnMarcar_Click(object? sender, EventArgs e) => MarcarTodos(true);
  private void btnDesmarcar_Click(object? sender, EventArgs e) => MarcarTodos(false);
  private void lstPrints_ItemChecked(object? sender, ItemCheckedEventArgs e) => AoMudarSelecao();
  private async void btnCriar_Click(object? sender, EventArgs e) => await CriarAsync();
  private async void btnReenviar_Click(object? sender, EventArgs e) => await ReenviarAsync();
  private void btnCopiar_Click(object? sender, EventArgs e) => CopiarChave();
  private void lnkDefeito_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => AbrirNoNavegador();
  private void btnFechar_Click(object? sender, EventArgs e) => Close();

  private void DefeitoForm_FormClosed(object? sender, FormClosedEventArgs e)
  {
    _cts?.Dispose();
    _miniaturas.Dispose();
    foreach (var b in _bitmapsMiniatura) b.Dispose();
    _bitmapsMiniatura.Clear();
  }

  // ---------- montagem ----------

  private static string RotuloItem(Evidencia ev)
  {
    var legenda = (ev.Legenda ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
    var texto = legenda.Length > 0 ? $"{ev.Etapa}: {legenda}" : ev.Etapa;
    return ModeloDefeito.Limitar(texto, 40);
  }

  private void CarregarMiniaturas()
  {
    foreach (var ev in _evidencias)
    {
      // o ImageList só guarda a referência até criar o handle: o Bitmap não pode ser descartado aqui
      // (descartar causava "Parameter is not valid" ao exibir a lista); é liberado no FormClosed
      var bmp = MiniaturaCentralizada(_repo.CaminhoImagem(_sessao, ev), _miniaturas.ImageSize);
      if (bmp == null) continue;
      _bitmapsMiniatura.Add(bmp);
      _miniaturas.Images.Add(bmp);
      _indiceIcone[ev.Id] = _miniaturas.Images.Count - 1;
    }
  }

  /// <summary>Print reduzido e centralizado numa tela do tamanho do ícone; null se a imagem não abrir.</summary>
  private static Bitmap? MiniaturaCentralizada(string arquivo, Size tamanho)
  {
    try
    {
      using var fs = File.OpenRead(arquivo);
      using var origem = new Bitmap(fs);
      var escala = Math.Min((double)(tamanho.Width - 4) / origem.Width, (double)(tamanho.Height - 4) / origem.Height);
      escala = Math.Min(escala, 1.0);
      var l = Math.Max(1, (int)(origem.Width * escala));
      var a = Math.Max(1, (int)(origem.Height * escala));
      var bmp = new Bitmap(tamanho.Width, tamanho.Height);
      using var g = Graphics.FromImage(bmp);
      g.Clear(Tema.Fundo);
      g.InterpolationMode = InterpolationMode.HighQualityBicubic;
      g.DrawImage(origem, (tamanho.Width - l) / 2, (tamanho.Height - a) / 2, l, a);
      using var borda = new Pen(Tema.Borda);
      g.DrawRectangle(borda, (tamanho.Width - l) / 2, (tamanho.Height - a) / 2, l - 1, a - 1);
      return bmp;
    }
    catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException or ExternalException)
    {
      return null;
    }
  }

  // ---------- texto e seleção ----------

  private List<Evidencia> Marcadas() =>
    lstPrints.CheckedItems.Cast<ListViewItem>().Select(i => (Evidencia)i.Tag!).OrderBy(e => e.Ordem).ToList();

  private static string ParaCaixa(string texto) => texto.Replace("\r\n", "\n").Replace("\n", "\r\n");

  private static string DaCaixa(string texto) => texto.Replace("\r\n", "\n").Trim();

  private void RestaurarModelo()
  {
    var marcadas = Marcadas();
    txtDescricao.Text = ParaCaixa(ModeloDefeito.Descricao(_sessao, marcadas, ModeloDefeito.Nomes(marcadas)));
    txtDescricao.SelectionStart = 0;
    txtDescricao.SelectionLength = 0;
  }

  /// <summary>Muda a seleção de prints: regenera só a seção "Evidências", sem mexer no que a QA editou no resto.</summary>
  private void AoMudarSelecao()
  {
    if (_carregando) return;
    var marcadas = Marcadas();
    var secao = ModeloDefeito.SecaoEvidencias(marcadas, ModeloDefeito.Nomes(marcadas));
    txtDescricao.Text = ParaCaixa(ModeloDefeito.SubstituirSecaoEvidencias(DaCaixa(txtDescricao.Text), secao));
  }

  private void MarcarTodos(bool marcar)
  {
    _carregando = true;
    foreach (ListViewItem i in lstPrints.Items) i.Checked = marcar;
    _carregando = false;
    AoMudarSelecao();
  }

  private void AtualizarContador()
  {
    var n = txtResumo.Text.Length;
    lblContador.Text = $"{n}/{ModeloDefeito.LimiteResumo}";
    lblContador.ForeColor = n >= ModeloDefeito.LimiteResumo ? Tema.Perigo : Tema.TextoSecundario;
  }

  // ---------- criação ----------

  private void BloquearEdicao(bool bloquear)
  {
    foreach (Control c in new Control[] { txtResumo, txtDescricao, lstPrints, chkDocx, btnRestaurar, btnMarcar, btnDesmarcar, btnCriar })
      c.Enabled = !bloquear;
  }

  private void Progresso(string texto)
  {
    if (IsDisposed) return;
    lblStatus.ForeColor = Tema.TextoSecundario;
    lblStatus.Text = texto;
  }

  private void Erro(string texto)
  {
    if (IsDisposed) return;
    lblStatus.ForeColor = Tema.Perigo;
    lblStatus.Text = texto;
  }

  private async Task CriarAsync()
  {
    if (_enviando || _defeito != null) return;   // protege contra duplo clique
    var resumo = txtResumo.Text.Replace("\r", " ").Replace("\n", " ").Trim();
    if (resumo.Length == 0)
    {
      MessageBox.Show(this, "Informe o resumo do defeito.", Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
      txtResumo.Focus();
      return;
    }
    if (_projeto.Length == 0)
    {
      Erro("A evidência não tem a chave da tarefa do Jira.");
      return;
    }

    _enviando = true;
    BloquearEdicao(true);
    _cts?.Dispose();
    _cts = new CancellationTokenSource();
    var ct = _cts.Token;
    var progresso = new Progress<string>(Progresso);
    try
    {
      var marcadas = Marcadas();
      var descricao = DaCaixa(txtDescricao.Text);
      var anexarDocx = chkDocx.Checked;
      var tentativas = 0;

      while (true)
      {
        var pedido = new PedidoDefeito(resumo, descricao, marcadas, anexarDocx, _extras);
        var r = await _registrador.RegistrarAsync(_sessao, pedido, progresso, ct);

        if (r.Situacao != SituacaoRegistro.FaltamCampos)
        {
          LembrarCamposRespondidos();
          _defeito = r.Defeito;
          MostrarResultado(r.Defeito!, r.Falhas, r.Aviso);
          _config.Jira.AnexarDocumentoWord = anexarDocx;
          _config.Salvar();
          return;
        }

        if (++tentativas > MaxTentativas)
        {
          Erro("O Jira continua recusando campos: " + Resumir(r.Erros));
          BloquearEdicao(false);
          return;
        }
        Progresso("O Jira exige campos obrigatórios...");
        if (!await ResolverCamposAsync(r.Erros, ct))
        {
          BloquearEdicao(false);
          return;
        }
      }
    }
    catch (OperationCanceledException)
    {
      if (!IsDisposed) { Progresso("Envio cancelado."); BloquearEdicao(_defeito != null); }
    }
    catch (JiraException ex)
    {
      Erro(ex.Mensagem);
      BloquearEdicao(false);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
    {
      Erro($"Não foi possível concluir: {ex.Message}");
      BloquearEdicao(false);
    }
    finally
    {
      _enviando = false;
      if (_fecharAoTerminar && !IsDisposed) Close();
    }
  }

  private static string Resumir(ErrosJira erros) =>
    string.Join("; ", erros.Campos.Select(c => $"{c.Key}: {c.Value}").Concat(erros.Mensagens));

  /// <summary>Descobre os metadados dos campos recusados e pergunta à QA. False = parar (sem nova tentativa).</summary>
  private async Task<bool> ResolverCamposAsync(ErrosJira erros, CancellationToken ct)
  {
    try
    {
      _meta ??= await _jira.CreateMetaAsync(_projeto, _tipo, ct);
    }
    catch (JiraException ex)
    {
      Erro($"O Jira recusou campos e não foi possível descobrir quais são: {ex.Mensagem}");
      return false;
    }

    if (erros.Campos.Count == 0)
    {
      Erro("O Jira recusou a criação: " + Resumir(erros));
      return false;
    }

    var pedidos = new List<CampoPedido>();
    foreach (var (id, mensagem) in erros.Campos)
    {
      var meta = _meta.FirstOrDefault(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase))
                 ?? _meta.FirstOrDefault(c => string.Equals(c.Nome, id, StringComparison.OrdinalIgnoreCase));
      // campo fixo (resumo, projeto...) ou valor que já enviamos e o Jira recusou de novo: perguntar outra vez não resolve
      if (meta != null && (RegistradorDefeito.CampoFixo(meta.Id) || _extras.ContainsKey(meta.Id))) meta = null;
      pedidos.Add(new CampoPedido(meta?.Id ?? id, meta?.Nome ?? id, mensagem, meta));
    }

    using var form = new CamposObrigatoriosForm(_projeto, pedidos, PadroesTestEvidence.Carregar().SugestoesDefeito(_config.Jira));
    var resultado = form.ShowDialog(this);
    if (form.SomenteAviso)
    {
      var nomes = string.Join(", ", pedidos.Where(p => !p.Suportado).Select(p => $"'{p.Nome}'"));
      Erro($"O Jira exige o campo {nomes}, que o TestEvidence ainda não sabe preencher. Crie o defeito manualmente.");
      return false;
    }
    if (resultado != DialogResult.OK)
    {
      Progresso("Criação cancelada.");
      return false;
    }

    foreach (var (nome, valor) in form.Valores)
    {
      _extras[nome] = valor?.DeepClone();
      if (form.Lembrar) _paraLembrar[nome] = valor?.DeepClone();
    }
    return true;
  }

  /// <summary>Grava, por projeto/tipo, os valores que a QA pediu para lembrar. Só depois que o defeito foi criado com eles.</summary>
  private void LembrarCamposRespondidos()
  {
    if (_paraLembrar.Count == 0) return;
    var chave = RegistradorDefeito.ChaveCampos(_projeto, _tipo);
    _config.Jira.CamposSalvosDefeito.TryGetValue(chave, out var atuais);
    _config.Jira.CamposSalvosDefeito[chave] = RegistradorDefeito.MesclarCamposSalvos(atuais, _paraLembrar);
    _config.Salvar();
    _paraLembrar.Clear();
  }

  // ---------- resultado ----------

  private void MostrarResultado(DefeitoRegistrado defeito, IReadOnlyList<FalhaAnexo> falhas, string aviso)
  {
    var pendentes = defeito.ArquivosPendentes.Count;
    lnkDefeito.Text = $"Defeito {defeito.Chave} criado";
    lnkDefeito.Visible = true;
    btnCopiar.Visible = true;
    btnCriar.Text = "Defeito criado";
    btnCriar.Enabled = false;

    if (pendentes == 0)
    {
      btnReenviar.Visible = false;
      txtFalhas.Visible = false;
      lblStatus.ForeColor = Tema.Sucesso;
      lblStatus.Text = defeito.ArquivosEnviados.Count > 0
        ? $"{defeito.ArquivosEnviados.Count} anexo(s) enviado(s)."
        : "Defeito criado, sem anexos.";
    }
    else
    {
      btnReenviar.Visible = true;
      btnReenviar.Enabled = true;
      txtFalhas.Visible = true;
      txtFalhas.Text = falhas.Count > 0
        ? string.Join(Environment.NewLine, falhas.Select(f => $"{f.NomeNoJira}: {f.Motivo}"))
        : string.Join(Environment.NewLine, defeito.ArquivosPendentes.Select(p => $"{NomeDe(defeito, p)}: pendente"));
      lblStatus.ForeColor = Tema.Alerta;
      lblStatus.Text = $"Defeito criado, mas {pendentes} anexo(s) não foram enviados.";
    }
    if (aviso.Length > 0) lblStatus.Text += " " + aviso;
  }

  private static string NomeDe(DefeitoRegistrado d, string relativo) =>
    d.NomesNoJira.TryGetValue(relativo, out var n) ? n : Path.GetFileName(relativo);

  private async Task ReenviarAsync()
  {
    if (_enviando || _defeito == null) return;
    _enviando = true;
    btnReenviar.Enabled = false;
    _cts?.Dispose();
    _cts = new CancellationTokenSource();
    try
    {
      var r = await _registrador.ReenviarPendentesAsync(_sessao, _defeito, new Progress<string>(Progresso), _cts.Token);
      if (!IsDisposed) MostrarResultado(_defeito, r.Falhas, r.Aviso);
    }
    catch (OperationCanceledException)
    {
      if (!IsDisposed) { Progresso("Envio cancelado."); btnReenviar.Enabled = true; }
    }
    catch (Exception ex) when (ex is JiraException or IOException or UnauthorizedAccessException)
    {
      if (!IsDisposed) { Erro(ex.Message); btnReenviar.Enabled = true; }
    }
    finally
    {
      _enviando = false;
      if (_fecharAoTerminar && !IsDisposed) Close();
    }
  }

  private void CopiarChave()
  {
    if (_defeito == null) return;
    try { Clipboard.SetText(_defeito.Chave); }
    catch (ExternalException) { }
  }

  private void AbrirNoNavegador()
  {
    if (_defeito == null) return;
    if (!Uri.TryCreate(_defeito.Url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)) return;
    try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); }
    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException) { }
  }

  private void DefeitoForm_FormClosing(object? sender, FormClosingEventArgs e)
  {
    if (!_enviando) return;
    // envio em andamento: pergunta e cancela; a janela fecha quando o envio terminar (o que já foi enviado fica registrado)
    if (MessageBox.Show(this, "Há um envio em andamento. Cancelar e fechar?\nO que já foi enviado ao Jira fica registrado na evidência.",
          Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
    {
      _fecharAoTerminar = true;
      try { _cts?.Cancel(); } catch (ObjectDisposedException) { }
    }
    e.Cancel = true;
  }
}
