using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Campos do cabeçalho da sessão, compartilhados entre Nova sessão e Revisão.</summary>
public sealed class CabecalhoSessaoPanel : TableLayoutPanel
{
  private readonly TextBox _tarefa = new() { Dock = DockStyle.Fill };
  private readonly ComboBox _cliente = ComboCatalogo();
  private readonly ComboBox _projeto = ComboCatalogo();
  private readonly Label _dicaCliente = Dica();
  private readonly Label _dicaProjeto = Dica();
  private readonly TextBox _titulo = new() { Dock = DockStyle.Fill };
  private readonly TextBox _requisito = Multilinha(60);
  private readonly TextBox _cenario = Multilinha(60);
  private readonly ComboBox _ambiente = new() { Dock = DockStyle.Fill };
  private readonly TextBox _testador = new() { Dock = DockStyle.Fill };
  private readonly TextBox? _etapas;
  private CatalogoClientes _catalogo = CatalogoClientes.Carregar();

  // ---------- Jira (só a UI; a conexão é a do shell, relida a cada novo painel) ----------
  private const int LimiteRequisito = 2000;
  private readonly Button _btnJira = Tema.ComoSecundario(new Button { Text = "Buscar no Jira", Size = new Size(124, 30) }, tamanhoFixo: true);
  private readonly Panel _espacoJira = new() { Dock = DockStyle.Right, Width = 8 };
  private CancellationTokenSource? _cts;
  private bool _buscando;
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

  public CabecalhoSessaoPanel(bool comEtapas)
  {
    ColumnCount = 2;
    Dock = DockStyle.Top;
    AutoSize = true;
    Padding = Padding.Empty;
    ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
    ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

    Linha("Tarefa *", CriarCampoTarefa(), 26, estilizar: false);
    Linha("Cliente", ComDica(_cliente, _dicaCliente), 44, estilizar: false);
    Linha("Projeto", ComDica(_projeto, _dicaProjeto), 44, estilizar: false);
    Linha("Título", _titulo, 26);
    Linha("Requisito", _requisito, 66);
    Linha("Cenário / Pré-condições", _cenario, 66);
    Linha("Ambiente", _ambiente, 26);
    Linha("Testador", _testador, 26);
    if (comEtapas)
    {
      _etapas = Multilinha(66);
      Linha("Etapas (uma por linha)", _etapas, 70);
    }

    _cliente.TextChanged += (_, _) => AoMudarCliente();
    _projeto.TextChanged += (_, _) => AtualizarDicas();
    CatalogoClientes.Alterado += AoAlterarCatalogo;
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing)
    {
      CatalogoClientes.Alterado -= AoAlterarCatalogo;
      try { _cts?.Cancel(); } catch (ObjectDisposedException) { }
      _cts?.Dispose();
    }
    base.Dispose(disposing);
  }

  /// <summary>Campo Tarefa com o botão "Buscar no Jira" à direita (visível só com o Jira configurado).</summary>
  private Control CriarCampoTarefa()
  {
    Tema.EstilizarCampo(_tarefa);
    _btnJira.Dock = DockStyle.Right;
    _btnJira.Visible = _espacoJira.Visible = ConexaoJira.Carregar().Configurada;
    _btnJira.Click += async (_, _) => await BuscarAsync(atualizar: false);
    _tarefa.KeyDown += (_, e) =>
    {
      if (e.KeyCode != Keys.Enter || !_btnJira.Visible) return;
      e.SuppressKeyPress = true;
      e.Handled = true;
      _ = BuscarAsync(atualizar: false);
    };

    var painel = new Panel { Dock = DockStyle.Fill, Height = 28 };
    painel.Controls.Add(_tarefa);
    painel.Controls.Add(_espacoJira);
    painel.Controls.Add(_btnJira);
    return painel;
  }

  private static ComboBox ComboCatalogo()
  {
    var c = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
    c.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    c.AutoCompleteSource = AutoCompleteSource.ListItems;
    Tema.EstilizarCampo(c);
    return c;
  }

  private static Label Dica() => new()
  {
    Text = "(novo, será criado)",
    AutoSize = true,
    Dock = DockStyle.Bottom,
    TextAlign = ContentAlignment.MiddleLeft,
    ForeColor = Tema.TextoSecundario,
    Padding = new Padding(0, 2, 0, 0),
    Visible = false
  };

  private static Panel ComDica(ComboBox combo, Label dica)
  {
    // a dica fica abaixo do combo, que mantém a mesma largura dos demais campos
    var painel = new Panel { Dock = DockStyle.Fill, Height = 28 };
    combo.Dock = DockStyle.Top;
    painel.Controls.Add(combo);
    painel.Controls.Add(dica);
    return painel;
  }

  private static TextBox Multilinha(int altura) => new()
  {
    Multiline = true,
    AcceptsReturn = true,
    ScrollBars = ScrollBars.None,
    Dock = DockStyle.Fill,
    Height = altura
  };

  private void Linha(string rotulo, Control campo, int altura, bool estilizar = true)
  {
    RowStyles.Add(new RowStyle(SizeType.Absolute, altura + 10));
    var lbl = Tema.Rotulo(rotulo);
    lbl.AutoSize = false;
    lbl.Dock = DockStyle.Fill;
    // em linhas altas (multilinha ou com dica) o rótulo fica alinhado ao topo do campo
    lbl.TextAlign = altura > 40 ? ContentAlignment.TopLeft : ContentAlignment.MiddleLeft;
    if (altura > 40) lbl.Padding = new Padding(0, 8, 0, 0);
    if (estilizar) Tema.EstilizarCampo(campo);
    Controls.Add(lbl);
    Controls.Add(campo);
  }

  public string Tarefa => _tarefa.Text.Trim();

  /// <summary>Leva o foco ao campo Cenário (novo cenário: é o único que a QA precisa preencher).</summary>
  public void FocarCenario() => _cenario.Focus();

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
    var texto = _cliente.Text;
    _cliente.Items.Clear();
    _cliente.Items.AddRange(_catalogo.Clientes.Where(c => c.Ativo).Select(c => c.Nome).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).Cast<object>().ToArray());
    _cliente.Text = texto;
  }

  private Cliente? ClienteDigitado()
  {
    var texto = _cliente.Text.Trim();
    return texto.Length == 0 ? null : _catalogo.Clientes.FirstOrDefault(c => VinculoCatalogo.NomeIgual(c.Nome, texto));
  }

  private void PreencherProjetos()
  {
    var texto = _projeto.Text;
    _projeto.Items.Clear();
    if (ClienteDigitado() is { } cliente)
      _projeto.Items.AddRange(cliente.Projetos.Where(p => p.Ativo).Select(p => p.Nome).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).Cast<object>().ToArray());
    _projeto.Text = texto;
  }

  private void AoMudarCliente()
  {
    _projeto.Enabled = _cliente.Text.Trim().Length > 0;
    PreencherProjetos();
    AtualizarDicas();
  }

  private void AtualizarDicas()
  {
    var cliente = ClienteDigitado();
    var textoCliente = _cliente.Text.Trim();
    var textoProjeto = _projeto.Text.Trim();
    _dicaCliente.Visible = textoCliente.Length > 0 && cliente == null;
    _dicaProjeto.Visible = textoCliente.Length > 0 && textoProjeto.Length > 0 &&
      (cliente == null || !cliente.Projetos.Any(p => VinculoCatalogo.NomeIgual(p.Nome, textoProjeto)));

    // a linha só reserva espaço para a dica quando ela aparece (linhas 1 e 2: Cliente e Projeto)
    RowStyles[1].Height = _dicaCliente.Visible ? 54 : 36;
    RowStyles[2].Height = _dicaProjeto.Visible ? 54 : 36;
  }

  public void Carregar(SessaoEvidencia s, IEnumerable<string> ambientes)
  {
    _catalogo = CatalogoClientes.Carregar();
    _tarefa.Text = s.Tarefa;
    var (cliente, projeto) = VinculoCatalogo.Nomes(s, _catalogo);
    PreencherClientes();
    _cliente.Text = cliente;
    PreencherProjetos();
    _projeto.Text = projeto;
    AoMudarCliente();
    _titulo.Text = s.Titulo;
    _requisito.Text = s.Requisito;
    _cenario.Text = s.Cenario;
    _ambiente.Items.Clear();
    _ambiente.Items.AddRange(ambientes.Cast<object>().ToArray());
    _ambiente.Text = s.Ambiente;
    _testador.Text = s.Testador;
    if (_etapas != null) _etapas.Text = string.Join(Environment.NewLine, s.Etapas);
    _jiraChave = s.JiraChave;
    _jiraUrl = s.JiraUrlIssue;
    _casoChave = s.CasoTesteChave;
    _passos = s.Passos.Select(Copiar).ToList();
    _jiraImportadoEm = s.JiraImportadoEm;
  }

  /// <summary>Copia os campos para a sessão; cliente e projeto novos são criados no catálogo agora (nunca ao sair do campo).</summary>
  public void Aplicar(SessaoEvidencia s)
  {
    s.Tarefa = _tarefa.Text.Trim();
    // se a QA trocou o projeto sugerido pela importação, a chave do Jira não é dela: não vincula
    var chaveJira = _jiraProjetoNome.Length > 0 && VinculoCatalogo.NomeIgual(_projeto.Text.Trim(), _jiraProjetoNome) ? _jiraProjetoChave : null;
    if (!VinculoCatalogo.Vincular(s, _cliente.Text, _projeto.Text, chaveJira))
    {
      MessageBox.Show(FindForm(),
        "Não foi possível gravar o cliente/projeto no catálogo compartilhado. A evidência será salva só com os nomes e o vínculo será refeito na próxima gravação.",
        "Catálogo de clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    s.Titulo = _titulo.Text.Trim();
    s.Requisito = _requisito.Text.Trim();
    s.Cenario = _cenario.Text.Trim();
    s.Ambiente = _ambiente.Text.Trim();
    s.Testador = _testador.Text.Trim();
    if (_etapas != null)
    {
      s.Etapas = _etapas.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).Distinct().ToList();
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
    _btnJira.Enabled = !ocupado;
    _tarefa.Enabled = !ocupado;
    (FindForm() ?? (Control)this).UseWaitCursor = ocupado;
  }

  /// <summary>Nunca lança: qualquer falha vira mensagem e a evidência segue manual.</summary>
  private async Task BuscarAsync(bool atualizar)
  {
    if (_buscando || IsDisposed) return;
    var chave = atualizar ? _jiraChave : _tarefa.Text.Trim();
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
        _tarefa.Focus();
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
    if (Conflito(_titulo, titulo) || Conflito(_requisito, requisito) || Conflito(_cenario, cenario))
    {
      substituir = MessageBox.Show(FindForm(), "Substituir os campos já preenchidos pelos do Jira?", "Buscar no Jira",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
    void Definir(TextBox campo, string novo)
    {
      if (novo.Length > 0 && (substituir || campo.Text.Trim().Length == 0)) campo.Text = novo;
    }
    Definir(_titulo, titulo);
    Definir(_requisito, requisito);
    Definir(_cenario, cenario);

    if (t.Chave.Length > 0) _tarefa.Text = t.Chave;
    _jiraChave = t.Chave;
    _jiraUrl = t.Url;
    _jiraImportadoEm = DateTime.Now;

    if (!atualizar) PreencherClienteProjeto(t);

    if (caso != null)
    {
      _casoChave = caso.Chave;
      _passos = caso.Passos.Select(Copiar).ToList();
      if (!atualizar && substituir && UsarPassosComoEtapas && _passos.Count > 0 && _etapas != null)
      {
        var etapas = _passos.Select((_, i) => $"Passo {i + 1}").Append("Resultado");
        _etapas.Text = string.Join(Environment.NewLine, etapas);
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
      _cliente.Text = cliente.Nome;   // AoMudarCliente recarrega a lista de projetos
      _projeto.Text = projeto.Nome;
      _jiraProjetoNome = projeto.Nome;
    }
    else if (t.ProjetoNome.Length > 0 && _projeto.Text.Trim().Length == 0)
    {
      // sugestão: o projeto será criado no catálogo, já com a chave, quando a evidência for confirmada
      _projeto.Text = t.ProjetoNome;
      _jiraProjetoNome = t.ProjetoNome;
    }
    AtualizarDicas();
  }
}
