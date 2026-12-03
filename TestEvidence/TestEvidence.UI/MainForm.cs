using System.ComponentModel;
using System.Diagnostics;
using AppsCm.Compartilhado;
using AppsCm.Compartilhado.UI;
using TestEvidence.Models;
using TestEvidence.Services;
using AppsCm.Visual;

namespace TestEvidence.UI;

public sealed partial class MainForm : FormTema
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

  private const int ColunaCenario = 4;

  /// <summary>True enquanto existe uma evidência ativa (barra flutuante aberta) — usado pelo shell ao fechar a aba.</summary>
  public bool EmSessaoAtiva => ControladorSessao.Ativo != null;

  private IWin32Window Dono => (IWin32Window?)ParentForm ?? this;

  public MainForm()
  {
    InitializeComponent();
    // larguras do designer (em 96 DPI; o WinForms não escala as colunas do ListView): são o mínimo de cada
    // coluna, e a sobra é repartida em AjustarColunas
    _larguraBase = lista.Columns.Cast<ColumnHeader>().Select(c => c.Width).ToArray();
    // depois do tema (que estica a última coluna ao criar a lista) e a cada mudança de área útil
    lista.HandleCreated += (_, _) => BeginInvoke(AjustarColunas);
    lista.ClientSizeChanged += (_, _) => AjustarColunas();
    Icon = IconeApp.Obter();
    // o designer do Visual Studio instancia a tela: nada de assinar eventos estáticos nem tocar em disco nesse caso
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

    ControladorSessao.EstadoMudou += AoEstadoMudar;
    CatalogoClientes.Alterado += AoAlterarCatalogo;
  }

  // ---------- botões e menus (os itens dos menus reaproveitam os handlers dos botões) ----------

  private void btnNova_Click(object? sender, EventArgs e) => NovaEvidencia();
  private void btnClientes_Click(object? sender, EventArgs e)
  {
    // o catálogo é o mesmo do shell; os combos desta tela se atualizam sozinhos pelo CatalogoClientes.Alterado
    using var f = new CatalogoClientesForm("test-evidence");
    f.ShowDialog(Dono);
  }
  private void btnConfig_Click(object? sender, EventArgs e) { using var f = new ConfigForm(_config); f.ShowDialog(Dono); }
  private void btnRevisao_Click(object? sender, EventArgs e) => AbrirRevisao();
  private void btnRetomar_Click(object? sender, EventArgs e) => Retomar(Selecionada);
  private void btnNovoCenario_Click(object? sender, EventArgs e) => NovoCenario();
  private void btnGerar_Click(object? sender, EventArgs e) => menuGerar.Show(btnGerar, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
  private void mnuGerarEvidencia_Click(object? sender, EventArgs e) => GerarDocumento();
  private void mnuGerarTarefa_Click(object? sender, EventArgs e) => GerarDocumentoDaTarefa();
  private void btnDefeito_Click(object? sender, EventArgs e) => RegistrarDefeito();
  private void btnAbrirDoc_Click(object? sender, EventArgs e) => AbrirDocumento();
  private void btnAbrirPasta_Click(object? sender, EventArgs e) => AbrirPasta();
  private void btnExcluir_Click(object? sender, EventArgs e) => Excluir();

  // ---------- lista ----------

  private void lista_SelectedIndexChanged(object? sender, EventArgs e) => AtualizarBotoes();
  private void lista_DoubleClick(object? sender, EventArgs e) => AbrirRevisao();

  // A largura que sobra além das larguras do designer é repartida entre as colunas de texto, com o Cenário
  // levando a maior parte (é ele que diferencia as evidências de uma mesma tarefa). As demais (Início, Prints,
  // Resultado, Status, Defeitos) ficam fixas. O esticar da última coluna do tema fica desligado nesta lista
  // (EsticarUltimaColuna = false no designer): o "-2" do ListView ajustaria Defeitos ao conteúdo.
  private readonly int[] _larguraBase = Array.Empty<int>();

  // peso de cada coluna na sobra: Tarefa, Cliente, Projeto, Título, Cenário (índices 0 a 4); as outras não crescem
  private static readonly double[] PesoSobra = { 1.0, 0.5, 1.0, 1.5, 3.0 };

  private void lista_Resize(object? sender, EventArgs e) => AjustarColunas();

  private void AjustarColunas()
  {
    if (_larguraBase.Length != lista.Columns.Count || !lista.IsHandleCreated) return;
    var bases = _larguraBase.Select(LogicalToDeviceUnits).ToArray();
    var sobra = lista.ClientSize.Width - bases.Sum();
    var somaPesos = PesoSobra.Sum();
    var usado = 0;
    for (var i = 0; i < lista.Columns.Count; i++)
    {
      var extra = sobra > 0 && i < PesoSobra.Length ? (int)(sobra * PesoSobra[i] / somaPesos) : 0;
      if (i == ColunaCenario && sobra > 0) extra = sobra - usado - Extras(sobra, somaPesos, ColunaCenario + 1);
      usado += extra;
      lista.Columns[i].Width = bases[i] + extra;
    }
  }

  // soma do que as colunas a partir de "inicio" recebem (para o Cenário ficar com o arredondamento)
  private static int Extras(int sobra, double somaPesos, int inicio)
  {
    var total = 0;
    for (var i = inicio; i < PesoSobra.Length; i++) total += (int)(sobra * PesoSobra[i] / somaPesos);
    return total;
  }

  // ---------- filtros ----------

  private void cboCliente_SelectionChangeCommitted(object? sender, EventArgs e) => AoMudarFiltro(() =>
  {
    _config.Filtro.ClienteId = ValorDe(cboCliente);
    _config.Filtro.ProjetoId = "";
  });

  private void cboProjeto_SelectionChangeCommitted(object? sender, EventArgs e) => AoMudarFiltro(() => _config.Filtro.ProjetoId = ValorDe(cboProjeto));

  private void cboStatus_SelectionChangeCommitted(object? sender, EventArgs e) => AoMudarFiltro(() =>
    _config.Filtro.Status = ValorDe(cboStatus) is { Length: > 0 } v ? Enum.Parse<StatusSessao>(v) : null);

  private void cboResultado_SelectionChangeCommitted(object? sender, EventArgs e) => AoMudarFiltro(() =>
    _config.Filtro.Resultado = ValorDe(cboResultado) is { Length: > 0 } v ? Enum.Parse<ResultadoTeste>(v) : null);

  private void chkAgrupar_CheckedChanged(object? sender, EventArgs e)
  {
    if (!_ajustandoFiltros) AoMudarFiltro(() => _config.AgruparLista = chkAgrupar.Checked);
  }

  private void txtBusca_TextChanged(object? sender, EventArgs e)
  {
    if (!_ajustandoFiltros) { timerBusca.Stop(); timerBusca.Start(); }
  }

  private void timerBusca_Tick(object? sender, EventArgs e)
  {
    timerBusca.Stop();
    AoMudarFiltro(() => _config.Filtro.Texto = txtBusca.Text.Trim());
  }

  private void btnLimpar_Click(object? sender, EventArgs e)
  {
    timerBusca.Stop();
    AoMudarFiltro(() =>
    {
      _config.Filtro = new FiltroLista();
      _ajustandoFiltros = true;
      txtBusca.Clear();
      _ajustandoFiltros = false;
    });
  }

  // ---------- ciclo de vida ----------

  private void MainForm_Shown(object? sender, EventArgs e) => Inicializar();
  private void MainForm_VisibleChanged(object? sender, EventArgs e) { if (Visible) Inicializar(); }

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
    chkAgrupar.Checked = _config.AgruparLista;
    txtBusca.Text = _config.Filtro.Texto;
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
    Preencher(cboStatus, new[]
    {
      new Opcao("", "(Todos)"),
      new Opcao(nameof(StatusSessao.EmAndamento), "Em andamento/Interrompida"),
      new Opcao(nameof(StatusSessao.Pausada), "Pausada"),
      new Opcao(nameof(StatusSessao.Finalizada), "Finalizada")
    }, _config.Filtro.Status?.ToString() ?? "");
    Preencher(cboResultado, new[]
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
    Definir(cboCliente, opcoesCliente, filtro.ClienteId);
    Definir(cboProjeto, opcoesProjeto, filtro.ProjetoId);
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

  private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
  {
    ControladorSessao.EstadoMudou -= AoEstadoMudar;
    CatalogoClientes.Alterado -= AoAlterarCatalogo;
    timerBusca.Dispose();
    // fechar a aba não pode deixar a barra órfã: a sessão fica Pausada em disco
    ControladorSessao.Ativo?.Encerrar();
  }

  private SessaoEvidencia? Selecionada => lista.SelectedItems.Count > 0 ? lista.SelectedItems[0].Tag as SessaoEvidencia : null;

  private void Atualizar()
  {
    if (!_inicializado) return;
    var selecionadaId = Selecionada?.Id;

    // memoriza os grupos recolhidos antes de recriá-los, para não reabrirem a cada print capturado
    foreach (ListViewGroup g in lista.Groups)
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

    lista.BeginUpdate();
    lista.Items.Clear();
    lista.Groups.Clear();
    lista.ShowGroups = _config.AgruparLista;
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
        lista.Groups.Add(grupo);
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
      lista.Items.Add(item);
    }
    lista.EndUpdate();
    if (IsHandleCreated) BeginInvoke(AjustarColunas);
    lblVazio.Visible = todas.Count == 0;
    lblMostrando.Text = filtro.Ativo ? $"Mostrando {sessoes.Count} de {todas.Count}" : "";
    var abertas = todas.Count(x => x.Status != StatusSessao.Finalizada);
    lblSubtitulo.Text = todas.Count == 0 ? "Nenhuma evidência registrada"
      : $"{todas.Count} {(todas.Count == 1 ? "evidência" : "evidências")}" + (abertas > 0 ? $" · {abertas} em aberto" : "");
    AtualizarBotoes();
  }

  private void AtualizarBotoes()
  {
    var s = Selecionada;
    var temSelecao = s != null;
    var semAtiva = ControladorSessao.Ativo == null;
    btnRevisao.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id;
    btnRetomar.Enabled = temSelecao && semAtiva;   // "Evidenciar": volta a capturar, como na revisão
    btnGerar.Enabled = btnRevisao.Enabled;
    btnNovoCenario.Enabled = temSelecao && semAtiva;
    btnDefeito.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id && FluxoDefeito.Pode(s);
    btnAbrirDoc.Enabled = temSelecao && !string.IsNullOrEmpty(s!.UltimoDocumentoGerado) && File.Exists(s.UltimoDocumentoGerado);
    btnAbrirPasta.Enabled = temSelecao;
    btnExcluir.Enabled = temSelecao && ControladorSessao.Ativo?.Sessao.Id != s!.Id;
    btnNova.Enabled = semAtiva;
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
