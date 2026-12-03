using System.ComponentModel;
using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Campos do cabeçalho da sessão, compartilhados entre Nova sessão e Revisão.
/// Layout no designer (CabecalhoSessaoPanel.Designer.cs); aqui ficam os dados, o catálogo e a importação do Jira.</summary>
public sealed partial class CabecalhoSessaoPanel : UserControl
{
  private CatalogoClientes _catalogo = null!;   // carregado no construtor (fora do Designer)

  // ---------- Jira (só a UI; a conexão é a do shell, relida a cada novo painel) ----------
  private const int LimiteRequisito = 2000;
  private CancellationTokenSource? _cts;
  private bool _buscando;
  private bool _comEtapas = true;
  private string _jiraProjetoChave = "";   // chave do projeto do Jira importado: vai para o catálogo ao confirmar
  private string _jiraProjetoNome = "";    // nome do projeto preenchido pela importação (a chave só vale se a QA o manteve)
  private string _jiraChave = "";
  private string _jiraUrl = "";
  private string _casoChave = "";
  private List<PassoCasoTeste> _passos = new();
  private DateTime? _jiraImportadoEm;

  /// <summary>Se verdadeiro, ao importar um caso as etapas viram "Passo 1..N" + "Resultado".</summary>
  public bool UsarPassosComoEtapas { get; set; } = true;

  /// <summary>Chave da tarefa importada do Jira (vazia se a sessão não veio do Jira).</summary>
  public string JiraChave => _jiraChave;

  /// <summary>Mostra o campo "Etapas (uma por linha)". Em tempo de projeto ele fica sempre visível, para poder ser editado.</summary>
  [DefaultValue(true)]
  public bool ComEtapas
  {
    get => _comEtapas;
    set
    {
      _comEtapas = value;
      if (DesignMode) return;
      rotEtapas.Visible = txtEtapas.Visible = value;
    }
  }

  public CabecalhoSessaoPanel()
  {
    InitializeComponent();
    // no Designer do Visual Studio o painel não lê dados do usuário nem se liga ao catálogo
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
    _catalogo = CatalogoClientes.Carregar();
    btnJira.Visible = pnlEspacoJira.Visible = ConexaoJira.Carregar().Configurada;
    CatalogoClientes.Alterado += AoAlterarCatalogo;
    Disposed += CabecalhoSessaoPanel_Disposed;
  }

  private void CabecalhoSessaoPanel_Disposed(object? sender, EventArgs e)
  {
    CatalogoClientes.Alterado -= AoAlterarCatalogo;
    try { _cts?.Cancel(); } catch (ObjectDisposedException) { }
    _cts?.Dispose();
  }

  private async void btnJira_Click(object? sender, EventArgs e) => await BuscarAsync(atualizar: false);

  private void txtTarefa_KeyDown(object? sender, KeyEventArgs e)
  {
    if (e.KeyCode != Keys.Enter || !btnJira.Visible) return;
    e.SuppressKeyPress = true;
    e.Handled = true;
    _ = BuscarAsync(atualizar: false);
  }

  private void cboCliente_TextChanged(object? sender, EventArgs e)
  {
    if (!DesignMode) AoMudarCliente();
  }

  private void cboProjeto_TextChanged(object? sender, EventArgs e)
  {
    if (!DesignMode) AtualizarDicas();
  }

  public string Tarefa => txtTarefa.Text.Trim();

  /// <summary>Leva o foco ao campo Cenário (novo cenário: é o único que a QA precisa preencher).</summary>
  public void FocarCenario() => txtCenario.Focus();

  // ---------- cliente e projeto (catálogo compartilhado) ----------

  private void AoAlterarCatalogo(object? sender, EventArgs e)
  {
    if (IsDisposed || !IsHandleCreated) return;
    BeginInvoke(() =>
    {
      _catalogo = CatalogoClientes.Carregar();
      PreencherClientes();
      PreencherProjetos();
      AtualizarDicas();
    });
  }

  private void PreencherClientes()
  {
    var texto = cboCliente.Text;
    cboCliente.Items.Clear();
    cboCliente.Items.AddRange(_catalogo.Clientes.Where(c => c.Ativo).Select(c => c.Nome).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).Cast<object>().ToArray());
    cboCliente.Text = texto;
  }

  private Cliente? ClienteDigitado()
  {
    var texto = cboCliente.Text.Trim();
    return texto.Length == 0 ? null : _catalogo.Clientes.FirstOrDefault(c => VinculoCatalogo.NomeIgual(c.Nome, texto));
  }

  private void PreencherProjetos()
  {
    var texto = cboProjeto.Text;
    cboProjeto.Items.Clear();
    if (ClienteDigitado() is { } cliente)
      cboProjeto.Items.AddRange(cliente.Projetos.Where(p => p.Ativo).Select(p => p.Nome).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).Cast<object>().ToArray());
    cboProjeto.Text = texto;
  }

  private void AoMudarCliente()
  {
    cboProjeto.Enabled = cboCliente.Text.Trim().Length > 0;
    PreencherProjetos();
    AtualizarDicas();
  }

  private void AtualizarDicas()
  {
    var cliente = ClienteDigitado();
    var textoCliente = cboCliente.Text.Trim();
    var textoProjeto = cboProjeto.Text.Trim();
    // a visibilidade vem de variáveis: Visible só devolve true com a tela já visível, e Carregar roda antes disso
    var dicaCliente = textoCliente.Length > 0 && cliente == null;
    var dicaProjeto = textoCliente.Length > 0 && textoProjeto.Length > 0 &&
      (cliente == null || !cliente.Projetos.Any(p => VinculoCatalogo.NomeIgual(p.Nome, textoProjeto)));
    rotDicaCliente.Visible = dicaCliente;
    rotDicaProjeto.Visible = dicaProjeto;

    // a linha só reserva espaço para a dica quando ela aparece (linhas 1 e 2: Cliente e Projeto); os px são do layout de 96 DPI
    tblCampos.RowStyles[1].Height = LogicalToDeviceUnits(dicaCliente ? 54 : 36);
    tblCampos.RowStyles[2].Height = LogicalToDeviceUnits(dicaProjeto ? 54 : 36);
  }

  /// <summary>Muda a altura das linhas Requisito e Cenário / Pré-condições (px do layout de 96 DPI). A Revisão usa campos maiores que a Nova evidência.</summary>
  public void DefinirAlturaCamposLongos(int altura)
  {
    tblCampos.RowStyles[4].Height = LogicalToDeviceUnits(altura);
    tblCampos.RowStyles[5].Height = LogicalToDeviceUnits(altura);
  }

  public void Carregar(SessaoEvidencia s)
  {
    _catalogo = CatalogoClientes.Carregar();
    txtTarefa.Text = s.Tarefa;
    var (cliente, projeto) = VinculoCatalogo.Nomes(s, _catalogo);
    PreencherClientes();
    cboCliente.Text = cliente;
    PreencherProjetos();
    cboProjeto.Text = projeto;
    AoMudarCliente();
    txtTitulo.Text = s.Titulo;
    txtRequisito.Text = s.Requisito;
    txtCenario.Text = s.Cenario;
    txtTestador.Text = s.Testador;
    if (ComEtapas) txtEtapas.Text = string.Join(Environment.NewLine, s.Etapas);
    _jiraChave = s.JiraChave;
    _jiraUrl = s.JiraUrlIssue;
    _casoChave = s.CasoTesteChave;
    _passos = s.Passos.Select(Copiar).ToList();
    _jiraImportadoEm = s.JiraImportadoEm;
  }

  /// <summary>Copia os campos para a sessão; cliente e projeto novos são criados no catálogo agora (nunca ao sair do campo).</summary>
  public void Aplicar(SessaoEvidencia s)
  {
    s.Tarefa = txtTarefa.Text.Trim();
    // se a QA trocou o projeto sugerido pela importação, a chave do Jira não é dela: não vincula
    var chaveJira = _jiraProjetoNome.Length > 0 && VinculoCatalogo.NomeIgual(cboProjeto.Text.Trim(), _jiraProjetoNome) ? _jiraProjetoChave : null;
    if (!VinculoCatalogo.Vincular(s, cboCliente.Text, cboProjeto.Text, chaveJira))
    {
      MessageBox.Show(FindForm(),
        "Não foi possível gravar o cliente/projeto no catálogo compartilhado. A evidência será salva só com os nomes e o vínculo será refeito na próxima gravação.",
        "Catálogo de clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    s.Titulo = txtTitulo.Text.Trim();
    s.Requisito = txtRequisito.Text.Trim();
    s.Cenario = txtCenario.Text.Trim();
    s.Testador = txtTestador.Text.Trim();
    if (ComEtapas)
    {
      s.Etapas = txtEtapas.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).Distinct().ToList();
      if (s.Etapas.Count == 0) s.Etapas.Add("Evidências");
      if (!s.Etapas.Contains(s.EtapaAtual)) s.EtapaAtual = s.Etapas[0];
    }
    s.JiraChave = _jiraChave;
    s.JiraUrlIssue = _jiraUrl;
    s.CasoTesteChave = _casoChave;
    s.Passos = _passos.Select(Copiar).ToList();
    s.JiraImportadoEm = _jiraImportadoEm;
  }

  private static PassoCasoTeste Copiar(PassoCasoTeste p) => new()
  {
    Ordem = p.Ordem, Descricao = p.Descricao, DadosTeste = p.DadosTeste, ResultadoEsperado = p.ResultadoEsperado
  };

  // ---------- importação do Jira ----------

  /// <summary>Rebusca título e caso de teste da tarefa já vinculada (botão "Atualizar do Jira" da Revisão).
  /// Não toca em cliente, projeto, etapas nem evidências.</summary>
  public Task AtualizarDoJiraAsync() => BuscarAsync(atualizar: true);

  private void Ocupado(bool ocupado)
  {
    btnJira.Enabled = !ocupado;
    txtTarefa.Enabled = !ocupado;
    (FindForm() ?? (Control)this).UseWaitCursor = ocupado;
  }

  /// <summary>Nunca lança: qualquer falha vira mensagem e a evidência segue manual.</summary>
  private async Task BuscarAsync(bool atualizar)
  {
    if (_buscando || IsDisposed) return;
    var chave = atualizar ? _jiraChave : txtTarefa.Text.Trim();
    if (chave.Length == 0)
    {
      MessageBox.Show(FindForm(), "Informe a tarefa para buscar no Jira.", "Buscar no Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }

    _buscando = true;
    _cts?.Dispose();
    _cts = new CancellationTokenSource();
    var ct = _cts.Token;
    Ocupado(true);
    try
    {
      var importador = new ImportadorTarefa(JiraClient.De(ConexaoJira.Carregar()));
      var tarefa = await importador.ImportarAsync(chave, ct);

      CasoTeste? caso = null;
      var semCasos = false;
      if (atualizar && _casoChave.Length > 0) caso = await importador.DetalharCasoAsync(_casoChave, ct);
      else if (tarefa.CasoDigitado != null) caso = tarefa.CasoDigitado;
      else if (tarefa.Casos.Count == 1) caso = await importador.DetalharCasoAsync(tarefa.Casos[0].Chave, ct);
      else if (tarefa.Casos.Count == 0) semCasos = true;
      else
      {
        Ocupado(false);   // o diálogo é modal: cursor normal
        using var escolher = new EscolherCasoTesteForm(tarefa.Casos, importador.DetalharCasoAsync);
        if (escolher.ShowDialog(FindForm()) == DialogResult.OK) caso = escolher.CasoEscolhido;
        if (IsDisposed) return;
        Ocupado(true);
      }

      if (IsDisposed || ct.IsCancellationRequested) return;
      AplicarImportacao(tarefa, caso, atualizar);
      if (semCasos)
        MessageBox.Show(FindForm(), "Nenhum caso de teste do Zephyr vinculado a esta tarefa. Preencha o cenário e as etapas manualmente.",
          "Buscar no Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    catch (OperationCanceledException) when (IsDisposed || ct.IsCancellationRequested)
    {
      // a tela foi fechada durante a busca
    }
    catch (JiraException ex)
    {
      if (!IsDisposed) MessageBox.Show(FindForm(), ex.Mensagem, "Buscar no Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception)
    {
      // fronteira da UI: nada vindo da rede pode derrubar o app
      if (!IsDisposed)
        MessageBox.Show(FindForm(), "Não foi possível consultar o Jira. A evidência segue manual.", "Buscar no Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
      _buscando = false;
      if (!IsDisposed)
      {
        Ocupado(false);
        txtTarefa.Focus();
      }
    }
  }

  private static string ParaCaixa(string texto) => texto.Replace("\r", "").Replace("\n", Environment.NewLine);

  private static string MontarCenario(CasoTeste caso)
  {
    var partes = new List<string> { $"{caso.Chave} - {caso.Nome}".Trim() };
    if (!string.IsNullOrWhiteSpace(caso.Objetivo)) partes.Add(caso.Objetivo.Trim());
    if (!string.IsNullOrWhiteSpace(caso.PreCondicao)) partes.Add("Pré-condição: " + caso.PreCondicao.Trim());
    return string.Join("\n", partes);
  }

  private void AplicarImportacao(TarefaImportada t, CasoTeste? caso, bool atualizar)
  {
    var titulo = ParaCaixa(t.Titulo.Trim());
    var requisito = t.Descricao.Trim();
    if (requisito.Length > LimiteRequisito) requisito = requisito[..(LimiteRequisito - 1)].TrimEnd() + "…";
    requisito = ParaCaixa(requisito);
    var cenario = caso == null ? "" : ParaCaixa(MontarCenario(caso));

    bool Conflito(TextBox campo, string novo) =>
      novo.Length > 0 && campo.Text.Trim().Length > 0 && campo.Text.Trim() != novo;
    var substituir = true;
    if (Conflito(txtTitulo, titulo) || Conflito(txtRequisito, requisito) || Conflito(txtCenario, cenario))
    {
      substituir = MessageBox.Show(FindForm(), "Substituir os campos já preenchidos pelos do Jira?", "Buscar no Jira",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
    void Definir(TextBox campo, string novo)
    {
      if (novo.Length > 0 && (substituir || campo.Text.Trim().Length == 0)) campo.Text = novo;
    }
    Definir(txtTitulo, titulo);
    Definir(txtRequisito, requisito);
    Definir(txtCenario, cenario);

    if (t.Chave.Length > 0) txtTarefa.Text = t.Chave;
    _jiraChave = t.Chave;
    _jiraUrl = t.Url;
    _jiraImportadoEm = DateTime.Now;

    if (!atualizar) PreencherClienteProjeto(t);

    if (caso != null)
    {
      _casoChave = caso.Chave;
      _passos = caso.Passos.Select(Copiar).ToList();
      if (!atualizar && substituir && UsarPassosComoEtapas && _passos.Count > 0 && ComEtapas)
      {
        var etapas = _passos.Select((_, i) => $"Passo {i + 1}").Append("Resultado");
        txtEtapas.Text = string.Join(Environment.NewLine, etapas);
      }
    }
  }

  private void PreencherClienteProjeto(TarefaImportada t)
  {
    _jiraProjetoChave = t.ProjetoChave;
    _jiraProjetoNome = "";
    _catalogo = CatalogoClientes.Carregar();
    if (t.ProjetoChave.Length > 0 && _catalogo.PorChaveJira(t.ProjetoChave) is { } achado)
    {
      var (cliente, projeto) = achado;
      cboCliente.Text = cliente.Nome;   // AoMudarCliente recarrega a lista de projetos
      cboProjeto.Text = projeto.Nome;
      _jiraProjetoNome = projeto.Nome;
    }
    else if (t.ProjetoNome.Length > 0 && cboProjeto.Text.Trim().Length == 0)
    {
      // sugestão: o projeto será criado no catálogo, já com a chave, quando a evidência for confirmada
      cboProjeto.Text = t.ProjetoNome;
      _jiraProjetoNome = t.ProjetoNome;
    }
    AtualizarDicas();
  }
}
