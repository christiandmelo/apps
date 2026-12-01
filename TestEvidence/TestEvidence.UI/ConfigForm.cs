using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;
using TestEvidence.Services.Nativo;

namespace TestEvidence.UI;

public sealed partial class ConfigForm : FormTema
{
  private readonly ConfiguracaoApp _config;
  private CancellationTokenSource? _ctsJira;
  private Dictionary<string, string> _camposSalvos = new();

  public ConfigForm(ConfiguracaoApp config)
  {
    InitializeComponent();
    _config = config;
    Icon = IconeApp.Obter();
    // AcceptButton fica vazio de propósito: o campo de etapas é multilinha (Enter insere linha)

    txtAtalhoEvidenciar.Text = config.AtalhoEvidenciar;
    txtAtalhoRepetir.Text = config.AtalhoRepetirRegiao;
    chkLegenda.Checked = config.PedirLegendaAposCaptura;
    chkMinimizar.Checked = config.MinimizarShellAoIniciar;
    txtPasta.Text = config.PastaSaidaDocumentos;
    txtEtapas.Text = string.Join(Environment.NewLine, config.EtapasPadrao);
    chkPassos.Checked = config.Jira.UsarPassosComoEtapas;
    cboTipoDefeito.Text = config.Jira.TipoSubtarefaDefeito;
    txtLabelsDefeito.Text = string.Join(", ", config.Jira.LabelsDefeito);
    chkDocxDefeito.Checked = config.Jira.AnexarDocumentoWord;
    _camposSalvos = new Dictionary<string, string>(config.Jira.CamposSalvosDefeito);
    AtualizarCamposSalvos(alterado: false);
    var conexao = ConexaoJira.Carregar();
    lblJira.Text = conexao.Configurada
      ? $"Conectado a {conexao.Url.Trim()}"
      : "Jira não configurado. Configure em apps-cm → Configurações.";
    btnTestarJira.Enabled = conexao.Configurada;
    btnBuscarTipos.Enabled = conexao.Configurada;
  }

  private async void btnTestarJira_Click(object? sender, EventArgs e) => await TestarJiraAsync();

  private async void btnBuscarTipos_Click(object? sender, EventArgs e) => await BuscarTiposAsync();

  private void btnEsquecer_Click(object? sender, EventArgs e) => EsquecerCampos();

  private void btnTestarAtalhos_Click(object? sender, EventArgs e) => TestarAtalhos();

  private void btnProcurarPasta_Click(object? sender, EventArgs e)
  {
    using var dlg = new FolderBrowserDialog { SelectedPath = _config.PastaSaidaEfetiva };
    if (dlg.ShowDialog(this) == DialogResult.OK) txtPasta.Text = dlg.SelectedPath;
  }

  private void btnSalvar_Click(object? sender, EventArgs e) => Salvar();

  private void ConfigForm_FormClosed(object? sender, FormClosedEventArgs e)
  {
    _ctsJira?.Cancel();
    _ctsJira?.Dispose();
  }

  private bool Validar()
  {
    foreach (var (texto, nome) in new[] { (txtAtalhoEvidenciar.Text, "evidenciar"), (txtAtalhoRepetir.Text, "repetir região") })
    {
      if (!AtalhoGlobal.TentarConverter(texto, out _, out var erro))
      {
        MessageBox.Show(this, $"Atalho de {nome}: {erro}", "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
      }
    }
    if (string.Equals(txtAtalhoEvidenciar.Text.Trim(), txtAtalhoRepetir.Text.Trim(), StringComparison.OrdinalIgnoreCase))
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
    var ok1 = atalhos.Registrar(100, txtAtalhoEvidenciar.Text);
    var ok2 = atalhos.Registrar(101, txtAtalhoRepetir.Text);
    atalhos.DesregistrarTodos();

    var msg = ok1 && ok2
      ? "Os dois atalhos estão livres."
      : "Em uso por outro app: " + string.Join(", ", new[] { ok1 ? null : txtAtalhoEvidenciar.Text, ok2 ? null : txtAtalhoRepetir.Text }.OfType<string>());
    MessageBox.Show(this, msg, "Testar atalhos", MessageBoxButtons.OK, ok1 && ok2 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
  }

  private async Task TestarJiraAsync()
  {
    btnTestarJira.Enabled = false;
    lblTesteJira.Text = "Testando…";
    lblTesteJira.ForeColor = Tema.TextoSecundario;
    _ctsJira?.Dispose();
    _ctsJira = new CancellationTokenSource();
    var ct = _ctsJira.Token;
    try
    {
      var usuario = await JiraClient.De(ConexaoJira.Carregar()).MyselfAsync(ct);
      if (IsDisposed) return;
      var nome = string.IsNullOrWhiteSpace(usuario.NomeExibicao) ? usuario.Nome : usuario.NomeExibicao;
      lblTesteJira.Text = $"Conectado como {nome}";
      lblTesteJira.ForeColor = Tema.Sucesso;
    }
    catch (OperationCanceledException) when (IsDisposed || ct.IsCancellationRequested)
    {
      return;
    }
    catch (JiraException ex)
    {
      if (IsDisposed) return;
      lblTesteJira.Text = ex.Mensagem;
      lblTesteJira.ForeColor = Tema.Perigo;
    }
    catch (Exception)
    {
      if (IsDisposed) return;
      lblTesteJira.Text = "Não foi possível consultar o Jira.";
      lblTesteJira.ForeColor = Tema.Perigo;
    }
    finally
    {
      if (!IsDisposed) btnTestarJira.Enabled = ConexaoJira.Carregar().Configurada;
    }
  }

  /// <summary>Lista os projetos/tipos com campos salvos. As mudanças só valem ao clicar em Salvar.</summary>
  private void AtualizarCamposSalvos(bool alterado)
  {
    var projetos = _camposSalvos.Keys.Select(k => k.Replace("|", " · ")).OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase).ToList();
    lblCamposSalvos.Text = projetos.Count == 0
      ? (alterado ? "Nenhum (será gravado ao salvar)" : "Nenhum projeto com campos salvos")
      : string.Join(", ", projetos);
    btnEsquecer.Enabled = projetos.Count > 0;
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

    btnBuscarTipos.Enabled = false;
    _ctsJira?.Dispose();
    _ctsJira = new CancellationTokenSource();
    var ct = _ctsJira.Token;
    try
    {
      var tipos = await JiraClient.De(ConexaoJira.Carregar()).TiposSubtarefaAsync(prompt.Valor, ct);
      if (IsDisposed) return;
      var atual = cboTipoDefeito.Text;
      cboTipoDefeito.Items.Clear();
      cboTipoDefeito.Items.AddRange(tipos.Cast<object>().ToArray());
      cboTipoDefeito.Text = atual;
      if (tipos.Count == 0)
        MessageBox.Show(this, "O projeto não tem tipos de subtarefa.", "Configurações", MessageBoxButtons.OK, MessageBoxIcon.Information);
      else
        cboTipoDefeito.DroppedDown = true;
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
      if (!IsDisposed) btnBuscarTipos.Enabled = ConexaoJira.Carregar().Configurada;
    }
  }

  private void Salvar()
  {
    if (!Validar()) return;
    _config.AtalhoEvidenciar = txtAtalhoEvidenciar.Text.Trim();
    _config.AtalhoRepetirRegiao = txtAtalhoRepetir.Text.Trim();
    _config.PedirLegendaAposCaptura = chkLegenda.Checked;
    _config.MinimizarShellAoIniciar = chkMinimizar.Checked;
    _config.PastaSaidaDocumentos = txtPasta.Text.Trim();
    _config.Jira.UsarPassosComoEtapas = chkPassos.Checked;
    if (cboTipoDefeito.Text.Trim().Length > 0) _config.Jira.TipoSubtarefaDefeito = cboTipoDefeito.Text.Trim();
    _config.Jira.LabelsDefeito = txtLabelsDefeito.Text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();
    _config.Jira.AnexarDocumentoWord = chkDocxDefeito.Checked;
    _config.Jira.CamposSalvosDefeito = new Dictionary<string, string>(_camposSalvos);
    var etapas = txtEtapas.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).Distinct().ToList();
    if (etapas.Count > 0) _config.EtapasPadrao = etapas;
    _config.Salvar();
    DialogResult = DialogResult.OK;
  }
}
