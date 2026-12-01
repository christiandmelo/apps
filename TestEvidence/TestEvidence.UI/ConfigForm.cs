using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;
using TestEvidence.Services.Nativo;

namespace TestEvidence.UI;

public sealed class ConfigForm : Form
{
  private readonly ConfiguracaoApp _config;
  private readonly TextBox _atalhoEvidenciar = new() { Dock = DockStyle.Fill };
  private readonly TextBox _atalhoRepetir = new() { Dock = DockStyle.Fill };
  private readonly CheckBox _chkLegenda = new() { Text = "Pedir legenda após cada captura", AutoSize = true };
  private readonly CheckBox _chkMinimizar = new() { Text = "Minimizar o apps-cm ao iniciar uma evidência", AutoSize = true };
  private readonly TextBox _pasta = new() { Dock = DockStyle.Fill };
  private readonly CheckBox _chkPassos = new() { Text = "Usar passos do caso de teste como etapas", AutoSize = true };
  private readonly Label _lblJira = new() { Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
  private readonly Label _lblTesteJira = new() { Dock = DockStyle.Fill, AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
  private readonly Button _btnTestarJira = Tema.ComoSecundario(new Button { Text = "Testar conexão", Size = new Size(120, 34) }, tamanhoFixo: true);
  private CancellationTokenSource? _ctsJira;
  private readonly ComboBox _cboTipoDefeito = new() { DropDownStyle = ComboBoxStyle.DropDown, Dock = DockStyle.Fill };
  private readonly TextBox _labelsDefeito = new() { Dock = DockStyle.Fill };
  private readonly CheckBox _chkDocxDefeito = new() { Text = "Anexar o documento Word ao defeito", AutoSize = true };
  private readonly Label _lblCamposSalvos = new() { Dock = DockStyle.Fill, AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
  private readonly Button _btnEsquecer = Tema.ComoSecundario(new Button { Text = "Esquecer campos salvos", Size = new Size(120, 34) }, tamanhoFixo: true);
  private readonly Button _btnBuscarTipos = Tema.ComoSecundario(new Button { Text = "Buscar tipos", Size = new Size(120, 34) }, tamanhoFixo: true);
  private Dictionary<string, string> _camposSalvos = new();
  private readonly TextBox _etapas = new() { Multiline = true, Dock = DockStyle.Fill, AcceptsReturn = true };

  public ConfigForm(ConfiguracaoApp config)
  {
    _config = config;
    Text = "Configurações";
    Icon = IconeApp.Obter();
    FormBorderStyle = FormBorderStyle.FixedDialog;
    StartPosition = FormStartPosition.CenterParent;
    MaximizeBox = MinimizeBox = false;
    ShowInTaskbar = false;
    ClientSize = new Size(800, 680);

    _atalhoEvidenciar.Text = config.AtalhoEvidenciar;
    _atalhoRepetir.Text = config.AtalhoRepetirRegiao;
    _chkLegenda.Checked = config.PedirLegendaAposCaptura;
    _chkMinimizar.Checked = config.MinimizarShellAoIniciar;
    _pasta.Text = config.PastaSaidaDocumentos;
    _etapas.Text = string.Join(Environment.NewLine, config.EtapasPadrao);
    _chkPassos.Checked = config.Jira.UsarPassosComoEtapas;
    _cboTipoDefeito.Text = config.Jira.TipoSubtarefaDefeito;
    _labelsDefeito.Text = string.Join(", ", config.Jira.LabelsDefeito);
    _chkDocxDefeito.Checked = config.Jira.AnexarDocumentoWord;
    _camposSalvos = new Dictionary<string, string>(config.Jira.CamposSalvosDefeito);
    AtualizarCamposSalvos(alterado: false);
    var conexao = ConexaoJira.Carregar();
    _lblJira.Text = conexao.Configurada
      ? $"Conectado a {conexao.Url.Trim()}"
      : "Jira não configurado. Configure em apps-cm → Configurações.";
    _btnTestarJira.Enabled = conexao.Configurada;
    _btnTestarJira.Dock = DockStyle.Fill;
    _btnTestarJira.Margin = new Padding(0, 0, 8, 0);
    _btnTestarJira.Click += async (_, _) => await TestarJiraAsync();
    _btnBuscarTipos.Dock = DockStyle.Fill;
    _btnBuscarTipos.Margin = new Padding(0, 0, 8, 0);
    _btnBuscarTipos.Enabled = conexao.Configurada;
    _btnBuscarTipos.Click += async (_, _) => await BuscarTiposAsync();
    _btnEsquecer.Dock = DockStyle.Fill;
    _btnEsquecer.Margin = new Padding(0, 0, 8, 0);
    _btnEsquecer.Click += (_, _) => EsquecerCampos();

    var testar = Tema.BotaoSecundario("Testar");
    testar.Dock = DockStyle.Fill;
    testar.Click += (_, _) => TestarAtalhos();
    var procurar = Tema.BotaoSecundario("...");
    procurar.Dock = DockStyle.Fill;
    procurar.Click += (_, _) =>
    {
      using var dlg = new FolderBrowserDialog { SelectedPath = _config.PastaSaidaEfetiva };
      if (dlg.ShowDialog(this) == DialogResult.OK) _pasta.Text = dlg.SelectedPath;
    };

    var grade = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, AutoSize = true, Padding = Padding.Empty };
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));

    void Linha(string rotulo, Control campo, Control? extra, int altura = 28)
    {
      grade.RowStyles.Add(new RowStyle(SizeType.Absolute, altura + 8));
      var lbl = Tema.Rotulo(rotulo);
      lbl.AutoSize = false;
      lbl.Dock = DockStyle.Fill;
      lbl.TextAlign = ContentAlignment.MiddleLeft;
      Tema.EstilizarCampo(campo);
      grade.Controls.Add(lbl);
      grade.Controls.Add(campo);
      if ((campo is CheckBox || campo == _lblJira) && extra is null) grade.SetColumnSpan(campo, 2);   // texto longo da caixa usa também a 3ª coluna
      else grade.Controls.Add(extra ?? new Label());
    }

    Linha("Atalho evidenciar", _atalhoEvidenciar, testar);
    Linha("Atalho repetir região", _atalhoRepetir, null);
    Linha("Pasta dos documentos", _pasta, procurar);
    Linha("Etapas padrão (uma por linha)", _etapas, null, 80);
    Linha("", _chkLegenda, null);
    Linha("", _chkMinimizar, null);
    Linha("Jira", _lblJira, null);
    Linha("", _lblTesteJira, _btnTestarJira);
    Linha("", _chkPassos, null);
    Linha("Tipo do defeito", _cboTipoDefeito, _btnBuscarTipos);
    Linha("Labels do defeito", _labelsDefeito, null);
    Linha("", _chkDocxDefeito, null);
    Linha("Campos salvos", _lblCamposSalvos, _btnEsquecer);

    var salvar = Tema.BotaoPrimario("Salvar");
    var cancelar = Tema.BotaoSecundario("Cancelar");
    cancelar.DialogResult = DialogResult.Cancel;
    salvar.Click += (_, _) => Salvar();

    FormClosed += (_, _) => { _ctsJira?.Cancel(); _ctsJira?.Dispose(); };

    var corpo = new Panel();
    corpo.Controls.Add(grade);
    Tema.Dialogo(this, corpo, salvar, cancelar);
    AcceptButton = null;   // campo de etapas é multilinha
  }

  private bool Validar()
  {
    foreach (var (texto, nome) in new[] { (_atalhoEvidenciar.Text, "evidenciar"), (_atalhoRepetir.Text, "repetir região") })
    {
      if (!AtalhoGlobal.TentarConverter(texto, out _, out var erro))
      {
        MessageBox.Show(this, $"Atalho de {nome}: {erro}", "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
      }
    }
    if (string.Equals(_atalhoEvidenciar.Text.Trim(), _atalhoRepetir.Text.Trim(), StringComparison.OrdinalIgnoreCase))
    {
      MessageBox.Show(this, "Os dois atalhos não podem ser iguais.", "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return false;
    }
    return true;
  }

  private void TestarAtalhos()
  {
    if (!Validar()) return;
    using var atalhos = new AtalhoGlobal();
    atalhos.Vincular(Handle);
    var ok1 = atalhos.Registrar(100, _atalhoEvidenciar.Text);
    var ok2 = atalhos.Registrar(101, _atalhoRepetir.Text);
    atalhos.DesregistrarTodos();

    var msg = ok1 && ok2
      ? "Os dois atalhos estão livres."
      : "Em uso por outro app: " + string.Join(", ", new[] { ok1 ? null : _atalhoEvidenciar.Text, ok2 ? null : _atalhoRepetir.Text }.OfType<string>());
    MessageBox.Show(this, msg, "Testar atalhos", MessageBoxButtons.OK, ok1 && ok2 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
  }

  private async Task TestarJiraAsync()
  {
    _btnTestarJira.Enabled = false;
    _lblTesteJira.Text = "Testando…";
    _lblTesteJira.ForeColor = Tema.TextoSecundario;
    _ctsJira?.Dispose();
    _ctsJira = new CancellationTokenSource();
    var ct = _ctsJira.Token;
    try
    {
      var usuario = await JiraClient.De(ConexaoJira.Carregar()).MyselfAsync(ct);
      if (IsDisposed) return;
      var nome = string.IsNullOrWhiteSpace(usuario.NomeExibicao) ? usuario.Nome : usuario.NomeExibicao;
      _lblTesteJira.Text = $"Conectado como {nome}";
      _lblTesteJira.ForeColor = Tema.Sucesso;
    }
    catch (OperationCanceledException) when (IsDisposed || ct.IsCancellationRequested)
    {
      return;
    }
    catch (JiraException ex)
    {
      if (IsDisposed) return;
      _lblTesteJira.Text = ex.Mensagem;
      _lblTesteJira.ForeColor = Tema.Perigo;
    }
    catch (Exception)
    {
      if (IsDisposed) return;
      _lblTesteJira.Text = "Não foi possível consultar o Jira.";
      _lblTesteJira.ForeColor = Tema.Perigo;
    }
    finally
    {
      if (!IsDisposed) _btnTestarJira.Enabled = ConexaoJira.Carregar().Configurada;
    }
  }

  /// <summary>Lista os projetos/tipos com campos salvos. As mudanças só valem ao clicar em Salvar.</summary>
  private void AtualizarCamposSalvos(bool alterado)
  {
    var projetos = _camposSalvos.Keys.Select(k => k.Replace("|", " · ")).OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase).ToList();
    _lblCamposSalvos.Text = projetos.Count == 0
      ? (alterado ? "Nenhum (será gravado ao salvar)" : "Nenhum projeto com campos salvos")
      : string.Join(", ", projetos);
    _btnEsquecer.Enabled = projetos.Count > 0;
  }

  private void EsquecerCampos()
  {
    if (_camposSalvos.Count == 0) return;
    if (MessageBox.Show(this, "Esquecer os campos obrigatórios salvos de todos os projetos? Eles serão perguntados de novo no próximo defeito.",
          "Configurações", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
    _camposSalvos.Clear();
    AtualizarCamposSalvos(alterado: true);
  }

  /// <summary>Pergunta a chave de um projeto e lista os tipos de subtarefa dele no Jira.</summary>
  private async Task BuscarTiposAsync()
  {
    var inicial = new SessaoRepository().Listar().Select(s => RegistradorDefeito.ProjetoDe(s.JiraChave)).FirstOrDefault(p => p.Length > 0) ?? "";
    using var prompt = new PromptForm("Tipos de subtarefa", "Chave do projeto no Jira (ex.: ABC):", inicial);
    if (prompt.ShowDialog(this) != DialogResult.OK || prompt.Valor.Length == 0) return;

    _btnBuscarTipos.Enabled = false;
    _ctsJira?.Dispose();
    _ctsJira = new CancellationTokenSource();
    var ct = _ctsJira.Token;
    try
    {
      var tipos = await JiraClient.De(ConexaoJira.Carregar()).TiposSubtarefaAsync(prompt.Valor, ct);
      if (IsDisposed) return;
      var atual = _cboTipoDefeito.Text;
      _cboTipoDefeito.Items.Clear();
      _cboTipoDefeito.Items.AddRange(tipos.Cast<object>().ToArray());
      _cboTipoDefeito.Text = atual;
      if (tipos.Count == 0)
        MessageBox.Show(this, "O projeto não tem tipos de subtarefa.", "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Information);
      else
        _cboTipoDefeito.DroppedDown = true;
    }
    catch (OperationCanceledException) when (IsDisposed || ct.IsCancellationRequested)
    {
      return;
    }
    catch (JiraException ex)
    {
      if (!IsDisposed) MessageBox.Show(this, ex.Mensagem, "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
      if (!IsDisposed) _btnBuscarTipos.Enabled = ConexaoJira.Carregar().Configurada;
    }
  }

  private void Salvar()
  {
    if (!Validar()) return;
    _config.AtalhoEvidenciar = _atalhoEvidenciar.Text.Trim();
    _config.AtalhoRepetirRegiao = _atalhoRepetir.Text.Trim();
    _config.PedirLegendaAposCaptura = _chkLegenda.Checked;
    _config.MinimizarShellAoIniciar = _chkMinimizar.Checked;
    _config.PastaSaidaDocumentos = _pasta.Text.Trim();
    _config.Jira.UsarPassosComoEtapas = _chkPassos.Checked;
    if (_cboTipoDefeito.Text.Trim().Length > 0) _config.Jira.TipoSubtarefaDefeito = _cboTipoDefeito.Text.Trim();
    _config.Jira.LabelsDefeito = _labelsDefeito.Text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();
    _config.Jira.AnexarDocumentoWord = _chkDocxDefeito.Checked;
    _config.Jira.CamposSalvosDefeito = new Dictionary<string, string>(_camposSalvos);
    var etapas = _etapas.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).Distinct().ToList();
    if (etapas.Count > 0) _config.EtapasPadrao = etapas;
    _config.Salvar();
    DialogResult = DialogResult.OK;
  }
}
