using System.Diagnostics;
using AppsCm.Compartilhado;
using TestEvidence.Models;
using TestEvidence.Services;
using AppsCm.Visual;

namespace TestEvidence.UI;

public sealed class MainForm : Form
{
  private sealed record Opcao(string Valor, string Texto)
  {
    public override string ToString() => Texto;
  }

  private readonly SessaoRepository _repo = new();
  private ConfiguracaoApp _config = new();
  private bool _inicializado;
  private bool _ajustandoFiltros;
  private readonly HashSet<string> _gruposRecolhidos = new();
  private readonly System.Windows.Forms.Timer _timerBusca = new() { Interval = 300 };

  private readonly ComboBox _filtroCliente = ComboFiltro(170);
  private readonly ComboBox _filtroProjeto = ComboFiltro(170);
  private readonly ComboBox _filtroStatus = ComboFiltro(150);
  private readonly ComboBox _filtroResultado = ComboFiltro(120);
  private readonly TextBox _filtroTexto = new() { PlaceholderText = "Buscar...", Width = 170, Margin = new Padding(0, 0, 14, 0) };
  private readonly CheckBox _agrupar = new() { Text = "Agrupar por cliente/projeto", AutoSize = true, Margin = new Padding(0, 4, 14, 0) };
  private readonly Button _btnLimpar = Tema.BotaoSecundario("Limpar");
  private readonly Label _lblMostrando = new() { AutoSize = true, ForeColor = Tema.TextoSecundario, Margin = new Padding(14, 6, 0, 0) };

  private readonly ListView _lista = new()
  {
    Dock = DockStyle.Fill,
    View = View.Details,
    FullRowSelect = true,
    MultiSelect = false,
    HideSelection = false
  };
  private readonly Label _vazio = new()
  {
    Dock = DockStyle.Fill,
    TextAlign = ContentAlignment.MiddleCenter,
    ForeColor = Tema.TextoSecundario,
    BackColor = Tema.Superficie,
    Text = "Nenhuma evidência ainda.\nClique em \"Nova evidência\" para começar.",
    Visible = false
  };
  private readonly Label _lblSubtitulo = new() { AutoSize = true, ForeColor = Tema.TextoSecundario, Location = new Point(21, 44) };
  private readonly Button _btnNova = Tema.BotaoPrimario("+ Nova evidência");
  private readonly Button _btnConfig = Tema.BotaoSecundario("Configurações");
  private readonly Button _btnRevisao = Tema.BotaoSecundario("Abrir revisão");
  private readonly Button _btnRetomar = Tema.BotaoSecundario("Retomar");
  private const int ColunaCenario = 4;
  private readonly Button _btnNovoCenario = Tema.BotaoSecundario("Novo cenário");
  private readonly Button _btnGerar = Tema.BotaoSecundario("Gerar documento ▾");
  private readonly Button _btnDefeito = Tema.BotaoSecundario("Registrar defeito");
  private readonly Button _btnAbrirDoc = Tema.BotaoSecundario("Abrir documento");
  private readonly Button _btnAbrirPasta = Tema.BotaoSecundario("Abrir pasta");
  private readonly Button _btnExcluir = Tema.BotaoPerigo("Excluir");

  /// <summary>True enquanto existe uma evidência ativa (barra flutuante aberta) — usado pelo shell ao fechar a aba.</summary>
  public bool EmSessaoAtiva => ControladorSessao.Ativo != null;

  private IWin32Window Dono => (IWin32Window?)ParentForm ?? this;

  public MainForm()
  {
    Text = "Evidência de Teste";
    Icon = IconeApp.Obter();
    ClientSize = new Size(1200, 620);
    MinimumSize = new Size(760, 440);
    StartPosition = FormStartPosition.CenterScreen;
    Tema.Aplicar(this);

    _lista.Columns.Add("Tarefa", 100);
    _lista.Columns.Add("Cliente", 90);
    _lista.Columns.Add("Projeto", 90);
    _lista.Columns.Add("Título", 150);
    _lista.Columns.Add("Cenário", 200);
    _lista.Columns.Add("Início", 135);
    _lista.Columns.Add("Prints", 65);
    _lista.Columns.Add("Resultado", 110);
    _lista.Columns.Add("Status", 95);
    _lista.Columns.Add("Defeitos", 90);
    _lista.GridLines = false;
    Tema.EstilizarLista(_lista);
    // o Cenário absorve a largura que sobra, para não surgir rolagem horizontal; a última coluna é esticada pelo tema
    // (é a coluna que diferencia as várias evidências de uma mesma tarefa)
    _lista.Resize += (_, _) =>
    {
      var outras = 0;
      for (var i = 0; i < _lista.Columns.Count; i++) if (i != ColunaCenario) outras += _lista.Columns[i].Width;
      var livre = _lista.ClientSize.Width - outras;
      if (livre >= 160) _lista.Columns[ColunaCenario].Width = livre;
    };

    // cabeçalho: título + resumo à esquerda, ações principais à direita
    var cabecalho = new FaixaComBorda { Dock = DockStyle.Top, Height = 76, Padding = new Padding(20, 0, 20, 0) };
    var titulo = new Label { Text = "Evidências de teste", Font = Tema.FonteTitulo, AutoSize = true, Location = new Point(18, 12) };
    var botoesTopo = new FlowLayoutPanel
    {
      Dock = DockStyle.Right,
      AutoSize = true,
      WrapContents = false,
      Padding = new Padding(0, 21, 0, 0),
      BackColor = Tema.Superficie
    };
    _btnNova.Margin = Padding.Empty;
    // o rodapé não comporta mais um botão sem esconder "Abrir documento"/"Abrir pasta": a ação do defeito fica aqui no topo
    botoesTopo.Controls.AddRange(new Control[] { _btnDefeito, _btnConfig, _btnNova });
    cabecalho.Controls.Add(titulo);
    cabecalho.Controls.Add(_lblSubtitulo);
    cabecalho.Controls.Add(botoesTopo);

    // corpo: cartão com a lista

    var cartao = new Cartao { Dock = DockStyle.Fill };
    cartao.Controls.Add(_lista);
    cartao.Controls.Add(_vazio);
    _vazio.BringToFront();

    // filtros em duas linhas (combos; busca + agrupar + limpar + contagem), alinhados à margem do cartão
    var linhaCombos = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false, Padding = Padding.Empty, Margin = Padding.Empty };
    linhaCombos.Controls.AddRange(new Control[]
    {
      RotuloFiltro("Cliente"), _filtroCliente, RotuloFiltro("Projeto"), _filtroProjeto,
      RotuloFiltro("Status"), _filtroStatus, RotuloFiltro("Resultado"), _filtroResultado
    });
    var linhaBusca = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, Padding = Padding.Empty, Margin = Padding.Empty };
    linhaBusca.Controls.AddRange(new Control[] { _filtroTexto, _agrupar, _btnLimpar, _lblMostrando });
    Tema.EstilizarCampo(_filtroTexto);
    _filtroTexto.Margin = new Padding(0, 0, 14, 0);
    _agrupar.Margin = new Padding(0, 4, 14, 0);
    _btnLimpar.Margin = Padding.Empty;
    _lblMostrando.Margin = new Padding(14, 6, 0, 0);
    var barraFiltros = new Panel { Dock = DockStyle.Top, Height = 76 };
    barraFiltros.Controls.Add(linhaBusca);
    barraFiltros.Controls.Add(linhaCombos);

    var corpo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
    corpo.Controls.Add(cartao);
    corpo.Controls.Add(barraFiltros);

    // rodapé: ações da evidência selecionada; Excluir separado à direita
    var rodape = new FaixaComBorda { BordaEmCima = true, Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(20, 14, 20, 0) };
    var acoes = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Tema.Superficie };
    acoes.Controls.AddRange(new Control[] { _btnRevisao, _btnRetomar, _btnNovoCenario, _btnGerar, _btnAbrirDoc, _btnAbrirPasta });
    var acoesPerigo = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, BackColor = Tema.Superficie };
    _btnExcluir.Margin = Padding.Empty;
    acoesPerigo.Controls.Add(_btnExcluir);
    rodape.Controls.Add(acoes);
    rodape.Controls.Add(acoesPerigo);

    var menu = new ContextMenuStrip();
    menu.Items.Add("Abrir revisão", null, (_, _) => AbrirRevisao());
    menu.Items.Add("Retomar", null, (_, _) => Retomar(Selecionada));
    menu.Items.Add("Novo cenário", null, (_, _) => NovoCenario());
    menu.Items.Add("Gerar documento", null, (_, _) => GerarDocumento());
    menu.Items.Add("Gerar documento da tarefa", null, (_, _) => GerarDocumentoDaTarefa());
    menu.Items.Add("Registrar defeito", null, (_, _) => RegistrarDefeito());
    menu.Items.Add("Abrir documento", null, (_, _) => AbrirDocumento());
    menu.Items.Add("Abrir pasta", null, (_, _) => AbrirPasta());
    menu.Items.Add("Excluir", null, (_, _) => Excluir());
    _lista.ContextMenuStrip = menu;

    // o rodapé já tem muitos botões: "Gerar documento" abre um menu com as duas opções
    var menuGerar = new ContextMenuStrip();
    menuGerar.Items.Add("Documento desta evidência", null, (_, _) => GerarDocumento());
    menuGerar.Items.Add("Documento da tarefa (vários cenários)...", null, (_, _) => GerarDocumentoDaTarefa());

    Controls.Add(corpo);
    Controls.Add(rodape);
    Controls.Add(cabecalho);

    _btnNova.Click += (_, _) => NovaEvidencia();
    _btnConfig.Click += (_, _) => { using var f = new ConfigForm(_config); f.ShowDialog(Dono); };
    _btnRevisao.Click += (_, _) => AbrirRevisao();
    _btnRetomar.Click += (_, _) => Retomar(Selecionada);
    _btnNovoCenario.Click += (_, _) => NovoCenario();
    _btnGerar.Click += (_, _) => menuGerar.Show(_btnGerar, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
    _btnDefeito.Click += (_, _) => RegistrarDefeito();
    _btnAbrirDoc.Click += (_, _) => AbrirDocumento();
    _btnAbrirPasta.Click += (_, _) => AbrirPasta();
    _btnExcluir.Click += (_, _) => Excluir();
    _lista.SelectedIndexChanged += (_, _) => AtualizarBotoes();
    _lista.DoubleClick += (_, _) => AbrirRevisao();

    ControladorSessao.EstadoMudou += AoEstadoMudar;
    CatalogoClientes.Alterado += AoAlterarCatalogo;

    _filtroCliente.SelectionChangeCommitted += (_, _) => AoMudarFiltro(() =>
    {
      _config.Filtro.ClienteId = ValorDe(_filtroCliente);
      _config.Filtro.ProjetoId = "";
    });
    _filtroProjeto.SelectionChangeCommitted += (_, _) => AoMudarFiltro(() => _config.Filtro.ProjetoId = ValorDe(_filtroProjeto));
    _filtroStatus.SelectionChangeCommitted += (_, _) => AoMudarFiltro(() =>
      _config.Filtro.Status = ValorDe(_filtroStatus) is { Length: > 0 } v ? Enum.Parse<StatusSessao>(v) : null);
    _filtroResultado.SelectionChangeCommitted += (_, _) => AoMudarFiltro(() =>
      _config.Filtro.Resultado = ValorDe(_filtroResultado) is { Length: > 0 } v ? Enum.Parse<ResultadoTeste>(v) : null);
    _agrupar.CheckedChanged += (_, _) => { if (!_ajustandoFiltros) AoMudarFiltro(() => _config.AgruparLista = _agrupar.Checked); };
    _filtroTexto.TextChanged += (_, _) => { if (!_ajustandoFiltros) { _timerBusca.Stop(); _timerBusca.Start(); } };
    _timerBusca.Tick += (_, _) =>
    {
      _timerBusca.Stop();
      AoMudarFiltro(() => _config.Filtro.Texto = _filtroTexto.Text.Trim());
    };
    _btnLimpar.Click += (_, _) =>
    {
      _timerBusca.Stop();
      AoMudarFiltro(() =>
      {
        _config.Filtro = new FiltroLista();
        _ajustandoFiltros = true;
        _filtroTexto.Clear();
        _ajustandoFiltros = false;
      });
    };
    Shown += (_, _) => Inicializar();
    VisibleChanged += (_, _) => { if (Visible) Inicializar(); };
    FormClosed += AoFechar;
  }

  private static ComboBox ComboFiltro(int largura)
  {
    var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = largura, Margin = new Padding(0, 0, 14, 0) };
    Tema.EstilizarCampo(c);
    return c;
  }

  private static Label RotuloFiltro(string texto)
  {
    var l = Tema.RotuloSecundario(texto);
    l.Margin = new Padding(0, 6, 6, 0);
    return l;
  }

  private static string ValorDe(ComboBox c) => (c.SelectedItem as Opcao)?.Valor ?? "";

  private static string GrupoChave(SessaoEvidencia s) => FiltroLista.ChaveCliente(s) + "|" + FiltroLista.ChaveProjeto(s);

  private void AoMudarFiltro(Action alterar)
  {
    if (_ajustandoFiltros || !_inicializado) return;
    alterar();
    _config.Salvar();
    Atualizar();
  }

  private void AoAlterarCatalogo(object? sender, EventArgs e)
  {
    if (IsDisposed || !IsHandleCreated) return;
    BeginInvoke(Atualizar);
  }

  // Sob o shell o Program.Main nunca roda: a inicialização vive aqui, de forma idempotente
  public void Inicializar()
  {
    if (_inicializado) return;
    _inicializado = true;
    try { Directory.CreateDirectory(CaminhoConfig.PastaSessoes); }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    _config = ConfiguracaoApp.Carregar();
    AplicarConfigNosControles();
    Atualizar();
  }

  private void AplicarConfigNosControles()
  {
    _ajustandoFiltros = true;
    _agrupar.Checked = _config.AgruparLista;
    _filtroTexto.Text = _config.Filtro.Texto;
    PreencherFixos();
    _ajustandoFiltros = false;
  }

  private void PreencherFixos()
  {
    static void Preencher(ComboBox c, IEnumerable<Opcao> opcoes, string valor)
    {
      c.Items.Clear();
      c.Items.AddRange(opcoes.Cast<object>().ToArray());
      c.SelectedItem = c.Items.Cast<Opcao>().FirstOrDefault(o => o.Valor == valor) ?? c.Items[0];
    }
    Preencher(_filtroStatus, new[]
    {
      new Opcao("", "(Todos)"),
      new Opcao(nameof(StatusSessao.EmAndamento), "Em andamento/Interrompida"),
      new Opcao(nameof(StatusSessao.Pausada), "Pausada"),
      new Opcao(nameof(StatusSessao.Finalizada), "Finalizada")
    }, _config.Filtro.Status?.ToString() ?? "");
    Preencher(_filtroResultado, new[]
    {
      new Opcao("", "(Todos)"),
      new Opcao(nameof(ResultadoTeste.Pendente), "Pendente"),
      new Opcao(nameof(ResultadoTeste.Aprovado), "Aprovado"),
      new Opcao(nameof(ResultadoTeste.Reprovado), "Reprovado"),
      new Opcao(nameof(ResultadoTeste.ComRessalvas), "Com ressalvas")
    }, _config.Filtro.Resultado?.ToString() ?? "");
  }

  /// <summary>Repopula Cliente e Projeto com base em todas as sessões, preservando a seleção (some se deixou de existir).</summary>
  private void PreencherFiltrosDinamicos(IReadOnlyList<SessaoEvidencia> todas, Func<SessaoEvidencia, (string cliente, string projeto)> nomes)
  {
    var filtro = _config.Filtro;
    var comparador = StringComparer.CurrentCultureIgnoreCase;

    var clientes = todas.Where(s => FiltroLista.ChaveCliente(s) != FiltroLista.SemCliente)
      .GroupBy(FiltroLista.ChaveCliente)
      .Select(g => new Opcao(g.Key, nomes(g.First()).cliente))
      .OrderBy(o => o.Texto, comparador)
      .ToList();
    var opcoesCliente = new List<Opcao> { new("", "(Todos)") };
    opcoesCliente.AddRange(clientes);
    if (todas.Any(s => FiltroLista.ChaveCliente(s) == FiltroLista.SemCliente))
      opcoesCliente.Add(new Opcao(FiltroLista.SemCliente, "(sem cliente)"));
    if (opcoesCliente.All(o => o.Valor != filtro.ClienteId)) filtro.ClienteId = "";

    var projetos = todas.Where(s => FiltroLista.ChaveProjeto(s).Length > 0 && (filtro.ClienteId.Length == 0 || FiltroLista.ChaveCliente(s) == filtro.ClienteId))
      .GroupBy(FiltroLista.ChaveProjeto)
      .Select(g => new Opcao(g.Key, nomes(g.First()).projeto))
      .OrderBy(o => o.Texto, comparador)
      .ToList();
    var opcoesProjeto = new List<Opcao> { new("", "(Todos)") };
    opcoesProjeto.AddRange(projetos);
    if (opcoesProjeto.All(o => o.Valor != filtro.ProjetoId)) filtro.ProjetoId = "";

    _ajustandoFiltros = true;
    Definir(_filtroCliente, opcoesCliente, filtro.ClienteId);
    Definir(_filtroProjeto, opcoesProjeto, filtro.ProjetoId);
    _ajustandoFiltros = false;

    static void Definir(ComboBox c, List<Opcao> opcoes, string valor)
    {
      c.Items.Clear();
      c.Items.AddRange(opcoes.Cast<object>().ToArray());
      c.SelectedItem = opcoes.First(o => o.Valor == valor);
    }
  }

  private void AoEstadoMudar(object? sender, EventArgs e)
  {
    if (IsDisposed || !IsHandleCreated) return;
    BeginInvoke(Atualizar);
  }

  private void AoFechar(object? sender, FormClosedEventArgs e)
  {
    ControladorSessao.EstadoMudou -= AoEstadoMudar;
    CatalogoClientes.Alterado -= AoAlterarCatalogo;
    _timerBusca.Dispose();
    // fechar a aba não pode deixar a barra órfã: a sessão fica Pausada em disco
    ControladorSessao.Ativo?.Encerrar();
  }

  private SessaoEvidencia? Selecionada => _lista.SelectedItems.Count > 0 ? _lista.SelectedItems[0].Tag as SessaoEvidencia : null;

  private void Atualizar()
  {
    if (!_inicializado) return;
    var selecionadaId = Selecionada?.Id;

    // memoriza os grupos recolhidos antes de recriá-los, para não reabrirem a cada print capturado
    foreach (ListViewGroup g in _lista.Groups)
    {
      if (g.Name is not { } nome) continue;
      if (g.CollapsedState == ListViewGroupCollapsedState.Collapsed) _gruposRecolhidos.Add(nome);
      else _gruposRecolhidos.Remove(nome);
    }

    var todas = _repo.Listar();
    var catalogo = CatalogoClientes.Carregar();
    (string cliente, string projeto) Nomes(SessaoEvidencia s) => VinculoCatalogo.Nomes(s, catalogo);
    PreencherFiltrosDinamicos(todas, Nomes);
    var filtro = _config.Filtro;
    var sessoes = todas.Where(s => filtro.Aceita(s, Nomes)).ToList();

    _lista.BeginUpdate();
    _lista.Items.Clear();
    _lista.Groups.Clear();
    _lista.ShowGroups = _config.AgruparLista;
    var grupos = new Dictionary<string, ListViewGroup>();
    if (_config.AgruparLista)
    {
      var ordenados = sessoes.GroupBy(GrupoChave)
        .Select(g => (chave: g.Key, qtd: g.Count(), nomes: Nomes(g.First()), semCliente: FiltroLista.ChaveCliente(g.First()) == FiltroLista.SemCliente))
        .OrderBy(g => g.semCliente)
        .ThenBy(g => g.nomes.cliente, StringComparer.CurrentCultureIgnoreCase)
        .ThenBy(g => g.nomes.projeto.Length == 0)
        .ThenBy(g => g.nomes.projeto, StringComparer.CurrentCultureIgnoreCase);
      foreach (var g in ordenados)
      {
        var titulo = g.semCliente ? "(sem cliente)"
          : g.nomes.projeto.Length > 0 ? $"{g.nomes.cliente} / {g.nomes.projeto}" : $"{g.nomes.cliente} / (sem projeto)";
        var grupo = new ListViewGroup(g.chave, $"{titulo} ({g.qtd})")
        {
          CollapsedState = _gruposRecolhidos.Contains(g.chave) ? ListViewGroupCollapsedState.Collapsed : ListViewGroupCollapsedState.Expanded
        };
        grupos[g.chave] = grupo;
        _lista.Groups.Add(grupo);
      }
    }
    foreach (var s in sessoes)
    {
      var (nomeCliente, nomeProjeto) = Nomes(s);
      var item = new ListViewItem(s.Tarefa) { Tag = s, UseItemStyleForSubItems = false };
      item.SubItems.Add(nomeCliente);
      item.SubItems.Add(nomeProjeto);
      item.SubItems.Add(s.Titulo);
      item.SubItems.Add(CenariosDaTarefa.PrimeiraLinha(s.Cenario));
      item.SubItems.Add(s.Inicio.ToString("dd/MM/yyyy HH:mm"));
      item.SubItems.Add(s.Evidencias.Count.ToString());
      var (textoResultado, corResultado) = s.Resultado switch
      {
        ResultadoTeste.Aprovado => ("Aprovado", Tema.Sucesso),
        ResultadoTeste.Reprovado => ("Reprovado", Tema.Perigo),
        ResultadoTeste.ComRessalvas => ("Com ressalvas", Tema.Alerta),
        _ => ("Pendente", Tema.TextoSecundario)
      };
      item.SubItems.Add(new ListViewItem.ListViewSubItem(item, textoResultado) { ForeColor = corResultado, Font = Tema.FonteSemibold });
      var ativa = ControladorSessao.Ativo?.Sessao.Id == s.Id;
      item.SubItems.Add(ativa ? "Em andamento" : s.Status switch
      {
        StatusSessao.EmAndamento => "Interrompida",
        StatusSessao.Pausada => "Pausada",
        _ => "Finalizada"
      });
      item.SubItems.Add(string.Join(", ", s.Defeitos.Select(d => d.Chave).Where(c => c.Length > 0)));
      if (s.Id == selecionadaId) item.Selected = true;
      if (_config.AgruparLista) item.Group = grupos[GrupoChave(s)];
      _lista.Items.Add(item);
    }
    _lista.EndUpdate();
    _vazio.Visible = todas.Count == 0;
    _lblMostrando.Text = filtro.Ativo ? $"Mostrando {sessoes.Count} de {todas.Count}" : "";
    var abertas = todas.Count(x => x.Status != StatusSessao.Finalizada);
    _lblSubtitulo.Text = todas.Count == 0 ? "Nenhuma evidência registrada"
      : $"{todas.Count} {(todas.Count == 1 ? "evidência" : "evidências")}" + (abertas > 0 ? $" · {abertas} em aberto" : "");
    AtualizarBotoes();
  }

  private void AtualizarBotoes()
  {
    var s = Selecionada;
    var temSelecao = s != null;
    var semAtiva = ControladorSessao.Ativo == null;
    _btnRevisao.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id;
    _btnRetomar.Enabled = temSelecao && semAtiva && s!.Status != StatusSessao.Finalizada;
    _btnGerar.Enabled = _btnRevisao.Enabled;
    _btnNovoCenario.Enabled = temSelecao && semAtiva;
    _btnDefeito.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id && FluxoDefeito.Pode(s);
    _btnAbrirDoc.Enabled = temSelecao && !string.IsNullOrEmpty(s!.UltimoDocumentoGerado) && File.Exists(s.UltimoDocumentoGerado);
    _btnAbrirPasta.Enabled = temSelecao;
    _btnExcluir.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id;
    _btnNova.Enabled = semAtiva;
  }

  private Form? FormularioDono => ParentForm;

  private void NovaEvidencia()
  {
    FluxoNovaEvidencia.Executar(Dono, _config, _repo, FormularioDono ?? this);
  }

  /// <summary>Nova evidência da mesma tarefa da selecionada, com os dados dela e só o cenário a preencher.</summary>
  private void NovoCenario()
  {
    if (Selecionada is not { } s || ControladorSessao.Ativo != null) return;
    var modelo = CenariosDaTarefa.NovoCenarioDe(_repo.Carregar(s.Id) ?? s);
    FluxoNovaEvidencia.Executar(Dono, _config, _repo, FormularioDono ?? this, modelo);
  }

  /// <summary>Documento único com os cenários (sessões) da tarefa da selecionada, na ordem e com a seleção escolhidas.</summary>
  private void GerarDocumentoDaTarefa()
  {
    if (Selecionada is not { } s || ControladorSessao.Ativo?.Sessao.Id == s.Id) return;
    var daTarefa = _repo.Listar()
      .Where(x => CenariosDaTarefa.MesmaTarefa(x, s))
      .OrderBy(x => x.Inicio)
      .ToList();
    using var form = new DocumentoTarefaForm(daTarefa, ControladorSessao.Ativo?.Sessao.Id);
    if (form.ShowDialog(Dono) != DialogResult.OK) return;
    GeradorDocumento.GerarConsolidado(Dono, form.Selecionadas, _repo, _config);
  }

  private void Retomar(SessaoEvidencia? sessao)
  {
    if (sessao == null) return;
    var completa = _repo.Carregar(sessao.Id) ?? sessao;
    ControladorSessao.Iniciar(completa, _config, _repo, FormularioDono ?? this);
  }

  private void AbrirRevisao()
  {
    if (Selecionada is not { } s || ControladorSessao.Ativo?.Sessao.Id == s.Id) return;
    var completa = _repo.Carregar(s.Id) ?? s;
    new RevisaoForm(completa, _repo, _config, FormularioDono ?? this).Show();
  }

  private void GerarDocumento()
  {
    if (Selecionada is not { } s || ControladorSessao.Ativo?.Sessao.Id == s.Id) return;
    var completa = _repo.Carregar(s.Id) ?? s;
    GeradorDocumento.Gerar(Dono, completa, _repo, _config);
  }

  /// <summary>Cria a subtarefa de defeito da evidência selecionada (a sessão é recarregada do disco).</summary>
  private void RegistrarDefeito()
  {
    if (Selecionada is not { } s || ControladorSessao.Ativo?.Sessao.Id == s.Id) return;
    var completa = _repo.Carregar(s.Id) ?? s;
    if (!FluxoDefeito.Pode(completa)) return;
    FluxoDefeito.Abrir(Dono, completa, _repo, _config);
    Atualizar();
  }

  private void AbrirDocumento()
  {
    if (Selecionada?.UltimoDocumentoGerado is { Length: > 0 } arq && File.Exists(arq))
      Abrir(arq);
  }

  private void AbrirPasta()
  {
    if (Selecionada is { } s)
      Abrir(_repo.PastaDa(s));
  }

  private static void Abrir(string caminho)
  {
    try { Process.Start(new ProcessStartInfo(caminho) { UseShellExecute = true }); }
    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException) { }
  }

  private void Excluir()
  {
    if (Selecionada is not { } s) return;
    if (MessageBox.Show(Dono, $"Excluir a evidência {s.Tarefa} e todos os prints? (vai para a Lixeira)", Text,
          MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
    try
    {
      _repo.ExcluirSessao(s.Id);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(Dono, $"Não foi possível excluir: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    Atualizar();
  }
}
