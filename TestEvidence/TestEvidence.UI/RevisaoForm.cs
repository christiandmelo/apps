using System.Diagnostics;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;

namespace TestEvidence.UI;

public sealed partial class RevisaoForm : FormTema
{
  private readonly SessaoEvidencia _sessao;
  private readonly SessaoRepository _repo;
  private readonly ConfiguracaoApp _config;
  private readonly Form? _shell;
  private readonly List<Image> _miniaturas = new();
  private bool _reconstruindo;

  /// <summary>Altura (px de 96 DPI) das linhas Requisito e Cenário / Pré-condições: maiores aqui do que na Nova evidência.</summary>
  private const int AlturaCamposLongos = 120;
  private const int LarguraMinimaPrints = 680;   // largura do painel dos prints no layout original (a coluna da esquerda cede o resto)

  public RevisaoForm(SessaoEvidencia sessao, SessaoRepository repo, ConfiguracaoApp config, Form? shell)
  {
    InitializeComponent();
    _sessao = sessao;
    _repo = repo;
    _config = config;
    _shell = shell;

    Text = $"Revisão — {sessao.Tarefa}";
    Icon = IconeApp.Obter();
    // sem AcceptButton nem CancelButton, como sempre foi: os campos multilinha usam Enter e fechar a tela já salva

    cabecalho.Carregar(sessao);
    cabecalho.DefinirAlturaCamposLongos(AlturaCamposLongos);
    rbAprovado.Checked = sessao.Resultado == ResultadoTeste.Aprovado;
    rbReprovado.Checked = sessao.Resultado == ResultadoTeste.Reprovado;
    rbRessalvas.Checked = sessao.Resultado == ResultadoTeste.ComRessalvas;
    txtObservacoes.Text = sessao.Observacoes;
    // "Atualizar do Jira" só existe para sessão importada do Jira
    btnAtualizar.Visible = sessao.JiraChave.Length > 0;
    btnDefeito.Enabled = FluxoDefeito.Pode(sessao);
    // opção escondida: só aparece com PermitirAjusteHorario ligado no configs.json
    btnAjustarHorario.Visible = config.PermitirAjusteHorario;

    // as caixas docadas não entram no cálculo da rolagem: a altura mínima do painel esquerdo é informada aqui
    // (cabeçalho + espaços + Resultado + no mínimo 70 px para Observações); abaixo disso aparece a barra de rolagem
    pnlEsquerda.AutoScrollMinSize = new Size(0, pnlEsquerda.Padding.Vertical + pnlTopoEsquerda.GetPreferredSize(new Size(pnlTopoEsquerda.Width, 0)).Height
      + pnlEspacoCima.Height + grpResultado.Height + pnlEspacoBaixo.Height + Dp(70));

    Reconstruir();
  }

  /// <summary>A janela foi pensada em 1200x800 (96 DPI): em telas com DPI maior ela escala e pode passar da área útil.
  /// Se passar, encolhe até caber; o painel da esquerda ganha barra de rolagem.</summary>
  protected override void OnLoad(EventArgs e)
  {
    base.OnLoad(e);
    var area = Screen.FromPoint(Cursor.Position).WorkingArea;
    var tamanho = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
    if (tamanho != Size)
    {
      Size = tamanho;
      if (StartPosition == FormStartPosition.CenterScreen) CenterToScreen();
    }
    // em tela menor a coluna da esquerda cede largura para o painel dos prints não ficar espremido
    pnlEsquerda.Width = Math.Clamp(ClientSize.Width - Dp(LarguraMinimaPrints), Dp(520), pnlEsquerda.Width);
  }

  /// <summary>O foco inicial cai em Observações (primeiro da ordem de tab) e a rolagem do painel esquerdo o acompanharia:
  /// ao abrir, volta ao topo para o cabeçalho aparecer.</summary>
  protected override void OnShown(EventArgs e)
  {
    base.OnShown(e);
    pnlEsquerda.AutoScrollPosition = Point.Empty;
  }

  /// <summary>Converte px do layout de 96 DPI para a escala atual (os cartões dos prints são criados em código, depois do escalonamento do Designer).</summary>
  private int Dp(int valor) => LogicalToDeviceUnits(valor);

  private void btnVoltar_Click(object? sender, EventArgs e) => VoltarAEvidenciar();

  private void btnSalvar_Click(object? sender, EventArgs e)
  {
    // salva e fecha (se algo falhar, a tela fica aberta com a mensagem do erro)
    if (!SalvarTudo()) return;
    PerguntarDefeitoSeReprovado();
    Close();
  }

  private void btnGerar_Click(object? sender, EventArgs e) => GerarDocumento();

  private void btnNovoCenario_Click(object? sender, EventArgs e) => NovoCenario();

  private void btnDefeito_Click(object? sender, EventArgs e) => RegistrarDefeito();

  private void btnAjustarHorario_Click(object? sender, EventArgs e) => AjustarHorario();

  // rebusca título e caso no Jira; não mexe nas evidências
  private async void btnAtualizar_Click(object? sender, EventArgs e)
  {
    btnAtualizar.Enabled = false;
    try { await cabecalho.AtualizarDoJiraAsync(); }
    finally { if (!IsDisposed) btnAtualizar.Enabled = true; }
  }

  private void flpEvidencias_SizeChanged(object? sender, EventArgs e) => AjustarLarguraItens();

  private void RevisaoForm_FormClosing(object? sender, FormClosingEventArgs e) => SalvarTudo(silencioso: true);

  private void RevisaoForm_FormClosed(object? sender, FormClosedEventArgs e)
  {
    LimparMiniaturas();
    ControladorSessao.NotificarEstado();
  }

  private ResultadoTeste ResultadoSelecionado =>
    rbAprovado.Checked ? ResultadoTeste.Aprovado :
    rbReprovado.Checked ? ResultadoTeste.Reprovado :
    rbRessalvas.Checked ? ResultadoTeste.ComRessalvas : ResultadoTeste.Pendente;

  private bool AplicarCampos()
  {
    if (cabecalho.Tarefa.Length == 0)
    {
      MessageBox.Show(this, "A tarefa é obrigatória.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
      return false;
    }
    cabecalho.Aplicar(_sessao);
    _sessao.Resultado = ResultadoSelecionado;
    _sessao.Observacoes = txtObservacoes.Text.Trim();
    return true;
  }

  private bool SalvarTudo(bool silencioso = false)
  {
    if (!AplicarCampos() && !silencioso) return false;
    try
    {
      _repo.Salvar(_sessao);
      return true;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(this, $"Não foi possível salvar a sessão: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return false;
    }
  }

  /// <summary>Soma um deslocamento ao horário de todos os prints (e ao início e fim da sessão). O próprio modal é a confirmação.</summary>
  private void AjustarHorario()
  {
    DateTime? primeiro = _sessao.Evidencias.Count > 0 ? _sessao.Evidencias.Min(ev => ev.CapturadoEm) : null;
    using var dlg = new AjustarHorarioForm(primeiro);
    if (dlg.ShowDialog(this) != DialogResult.OK) return;
    AjusteHorario.Aplicar(_sessao, dlg.Deslocamento);
    SalvarTudo(silencioso: true);
    Reconstruir();
  }

  // ---------- lista de evidências ----------

  private void LimparMiniaturas()
  {
    foreach (var m in _miniaturas) m.Dispose();
    _miniaturas.Clear();
  }

  private void Reconstruir()
  {
    _reconstruindo = true;
    flpEvidencias.SuspendLayout();
    var antigos = flpEvidencias.Controls.Cast<Control>().ToList();
    flpEvidencias.Controls.Clear();
    foreach (var c in antigos) c.Dispose();
    LimparMiniaturas();

    var etapas = _sessao.Etapas.Concat(_sessao.Evidencias.Select(e => e.Etapa).Except(_sessao.Etapas)).ToList();
    foreach (var etapa in etapas)
    {
      var itens = _sessao.Evidencias.Where(e => e.Etapa == etapa).OrderBy(e => e.Ordem).ToList();
      if (itens.Count == 0) continue;
      flpEvidencias.Controls.Add(new Label
      {
        Text = etapa,
        Font = Tema.FonteSemibold,
        AutoSize = true,
        Margin = new Padding(Dp(4), Dp(10), 0, Dp(4))
      });
      foreach (var ev in itens)
        flpEvidencias.Controls.Add(CriarItem(ev, itens, etapas));
    }
    if (_sessao.Evidencias.Count == 0)
      flpEvidencias.Controls.Add(new Label { Text = "Nenhuma evidência capturada.", AutoSize = true, Margin = new Padding(Dp(8)) });

    flpEvidencias.ResumeLayout();
    _reconstruindo = false;
    AjustarLarguraItens();
  }

  private void AjustarLarguraItens()
  {
    if (_reconstruindo) return;
    var largura = Math.Max(Dp(300), flpEvidencias.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - Dp(8));
    foreach (Control c in flpEvidencias.Controls)
      if (c is Panel) c.Width = largura;
  }

  private Control CriarItem(Evidencia ev, List<Evidencia> grupo, List<string> etapas)
  {
    var painel = new Cartao { Height = Dp(128), Margin = new Padding(0, Dp(2), 0, Dp(8)) };

    var figura = new PictureBox
    {
      Left = Dp(8), Top = Dp(8), Width = Dp(176), Height = Dp(112),
      SizeMode = PictureBoxSizeMode.Zoom,
      BorderStyle = BorderStyle.None,
      BackColor = Tema.Fundo,
      Cursor = Cursors.Hand
    };
    var arquivo = _repo.CaminhoImagem(_sessao, ev);
    var miniatura = CarregarMiniatura(arquivo, Dp(176), Dp(112));
    if (miniatura != null) { figura.Image = miniatura; _miniaturas.Add(miniatura); }
    figura.DoubleClick += (_, _) => AbrirArquivo(arquivo);

    var cboEtapa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Left = Dp(196), Top = Dp(8), Width = Dp(150) };
    Tema.EstilizarCampo(cboEtapa);
    cboEtapa.Items.AddRange(etapas.Cast<object>().ToArray());
    cboEtapa.SelectedItem = ev.Etapa;
    cboEtapa.SelectedIndexChanged += (_, _) =>
    {
      if (_reconstruindo || cboEtapa.SelectedItem is not string nova || nova == ev.Etapa) return;
      ev.Etapa = nova;
      ev.Ordem = _sessao.Evidencias.Max(e => e.Ordem) + 1;
      SalvarTudo(silencioso: true);
      BeginInvoke(Reconstruir);
    };

    var lblHora = Tema.Rotulo($"{ev.CapturadoEm:dd/MM HH:mm:ss}");
    lblHora.Left = Dp(356); lblHora.Top = Dp(13);

    var idx = grupo.IndexOf(ev);
    var btnSobe = PequenoSecundario("↑", Dp(196), Dp(42)); btnSobe.Enabled = idx > 0;
    var btnDesce = PequenoSecundario("↓", Dp(236), Dp(42)); btnDesce.Enabled = idx < grupo.Count - 1;
    var btnExcluir = Tema.BotaoPerigo("Excluir");
    // largura fixa sem o padding do tema: com ele, "Excluir" em semibold quebrava em duas linhas
    btnExcluir.AutoSize = false; btnExcluir.Size = new Size(Dp(84), Dp(30)); btnExcluir.MinimumSize = Size.Empty; btnExcluir.Padding = Padding.Empty;
    btnExcluir.Location = new Point(Dp(280), Dp(42));
    btnSobe.Click += (_, _) => Mover(grupo, idx, -1);
    btnDesce.Click += (_, _) => Mover(grupo, idx, +1);
    btnExcluir.Click += (_, _) => Excluir(ev);

    var txtLegenda = new TextBox
    {
      Left = Dp(196), Top = Dp(78), Height = Dp(42),
      Multiline = true, ScrollBars = ScrollBars.None, AcceptsReturn = true,
      Text = ev.Legenda,
      Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
    };
    txtLegenda.TextChanged += (_, _) => ev.Legenda = txtLegenda.Text.Trim();
    Tema.EstilizarCampo(txtLegenda);
    txtLegenda.MinimumSize = new Size(0, Dp(42));
    painel.Resize += (_, _) => txtLegenda.Width = Math.Max(Dp(100), painel.ClientSize.Width - Dp(196) - Dp(8));

    painel.Controls.AddRange(new Control[] { figura, cboEtapa, lblHora, btnSobe, btnDesce, btnExcluir, txtLegenda });
    painel.Width = Dp(700);
    txtLegenda.Width = Dp(500);
    return painel;
  }

  private Button PequenoSecundario(string texto, int x, int y)
  {
    var b = Tema.BotaoSecundario(texto);
    b.AutoSize = false;
    b.MinimumSize = Size.Empty;
    b.Size = new Size(Dp(32), Dp(30));
    b.Padding = Padding.Empty;
    b.Location = new Point(x, y);
    return b;
  }

  private void Mover(List<Evidencia> grupo, int idx, int delta)
  {
    var a = grupo[idx];
    var b = grupo[idx + delta];
    (a.Ordem, b.Ordem) = (b.Ordem, a.Ordem);
    SalvarTudo(silencioso: true);
    BeginInvoke(Reconstruir);
  }

  private void Excluir(Evidencia ev)
  {
    if (MessageBox.Show(this, "Excluir esta evidência e o print correspondente?", Text,
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
    try
    {
      _repo.ExcluirEvidencia(_sessao, ev);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(this, $"Não foi possível excluir: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    BeginInvoke(Reconstruir);
  }

  private static Bitmap? CarregarMiniatura(string arquivo, int maxL, int maxA)
  {
    try
    {
      using var fs = File.OpenRead(arquivo);
      using var origem = new Bitmap(fs);
      var escala = Math.Min(1.0, Math.Min((double)maxL / origem.Width, (double)maxA / origem.Height));
      var l = Math.Max(1, (int)(origem.Width * escala));
      var a = Math.Max(1, (int)(origem.Height * escala));
      var bmp = new Bitmap(l, a);
      using var g = Graphics.FromImage(bmp);
      g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
      g.DrawImage(origem, 0, 0, l, a);
      return bmp;
    }
    catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
    {
      return null;
    }
  }

  private static void AbrirArquivo(string caminho)
  {
    try { Process.Start(new ProcessStartInfo(caminho) { UseShellExecute = true }); }
    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException) { }
  }

  // ---------- ações ----------

  private void VoltarAEvidenciar()
  {
    if (!SalvarTudo()) return;
    var ctl = ControladorSessao.Iniciar(_sessao, _config, _repo, _shell);
    if (ctl != null) Close();
  }

  private void GerarDocumento()
  {
    if (!SalvarTudo()) return;
    GeradorDocumento.Gerar(this, _sessao, _repo, _config);
  }

  /// <summary>Salva a revisão e abre a criação do defeito no Jira.</summary>
  private void RegistrarDefeito()
  {
    if (!SalvarTudo()) return;
    FluxoDefeito.Abrir(this, _sessao, _repo, _config);   // o registrador grava o defeito na sessão logo após criá-lo
  }

  /// <summary>Ao salvar uma evidência reprovada e sem defeito, oferece registrar um (só se o Jira estiver pronto).</summary>
  private void PerguntarDefeitoSeReprovado()
  {
    if (_sessao.Resultado != ResultadoTeste.Reprovado || _sessao.Defeitos.Count > 0 || !FluxoDefeito.Pode(_sessao)) return;
    if (MessageBox.Show(this, "Registrar um defeito no Jira para esta evidência?", Text,
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
      RegistrarDefeito();
  }

  /// <summary>Nova evidência da mesma tarefa: salva esta revisão, abre o diálogo com os dados da tarefa e começa a capturar.</summary>
  private void NovoCenario()
  {
    if (!SalvarTudo()) return;
    var ctl = FluxoNovaEvidencia.Executar(this, _config, _repo, _shell, CenariosDaTarefa.NovoCenarioDe(_sessao));
    if (ctl != null) Close();
  }
}
