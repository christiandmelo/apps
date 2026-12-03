using System.Reflection;
using AppsCm.Visual;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o MainForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.
/// Nunca mostra a tela nem chama Inicializar: isso leria e gravaria a configuração real do usuário.</summary>
public sealed class MainFormDesignerTests
{
  private const string Tela = "MainForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCabecalho", typeof(FaixaComBorda)), ("lblTitulo", typeof(Label)), ("lblSubtitulo", typeof(RotuloSecundario)),
    ("flpBotoesTopo", typeof(FlowLayoutPanel)), ("btnDefeito", typeof(BotaoSecundario)), ("btnClientes", typeof(BotaoSecundario)), ("btnConfig", typeof(BotaoSecundario)), ("btnNova", typeof(BotaoPrimario)),
    ("pnlCorpo", typeof(Panel)), ("pnlFiltros", typeof(Panel)), ("flpCombos", typeof(FlowLayoutPanel)), ("flpBusca", typeof(FlowLayoutPanel)),
    ("cboCliente", typeof(CampoCombo)), ("cboProjeto", typeof(CampoCombo)), ("cboStatus", typeof(CampoCombo)), ("cboResultado", typeof(CampoCombo)),
    ("txtBusca", typeof(CampoTexto)), ("chkAgrupar", typeof(CheckBox)), ("btnLimpar", typeof(BotaoSecundario)), ("lblMostrando", typeof(RotuloSecundario)),
    ("crtLista", typeof(Cartao)), ("lista", typeof(ListaTema)), ("lblVazio", typeof(RotuloSecundario)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpAcoes", typeof(FlowLayoutPanel)), ("flpAcoesPerigo", typeof(FlowLayoutPanel)),
    ("btnRevisao", typeof(BotaoSecundario)), ("btnRetomar", typeof(BotaoSecundario)), ("btnNovoCenario", typeof(BotaoSecundario)), ("btnGerar", typeof(BotaoSecundario)),
    ("btnAbrirDoc", typeof(BotaoSecundario)), ("btnAbrirPasta", typeof(BotaoSecundario)), ("btnExcluir", typeof(BotaoPerigo)),
    ("menuLista", typeof(ContextMenuStrip)), ("menuGerar", typeof(ContextMenuStrip)), ("timerBusca", typeof(System.Windows.Forms.Timer)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private static IEnumerable<string> Filhos(object form, string painel) => Campo<Control>(form, painel).Controls.Cast<Control>().Select(c => c.Name);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      foreach (var (nome, tipo) in Controles)
      {
        var c = DesignerEstilo.Campo(form, nome);
        Assert.True(c is not null, $"campo {nome} não foi criado");
        Assert.IsType(tipo, c);
        if (c is Control ctl) Assert.Equal(nome, ctl.Name);
      }
    });
  }

  [Fact]
  public void Tela_mantem_as_propriedades_originais()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      Assert.IsAssignableFrom<FormTema>(form);
      Assert.Equal("Evidência de Teste", form.Text);
      Assert.Equal(FormStartPosition.CenterScreen, form.StartPosition);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(760, 440)), form.MinimumSize);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(1200, 620)), form.ClientSize);
      Assert.NotNull(form.Icon);
      Assert.Equal(new[] { "pnlCorpo", "pnlRodape", "pnlCabecalho" }, form.Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(DockStyle.Top, Campo<Control>(form, "pnlCabecalho").Dock);
      Assert.Equal(DockStyle.Bottom, Campo<Control>(form, "pnlRodape").Dock);
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "pnlCorpo").Dock);
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      Assert.False(Campo<FaixaComBorda>(form, "pnlCabecalho").BordaEmCima);
      Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
      Assert.Equal(new Padding(20, 14, 20, 0), Campo<Control>(form, "pnlRodape").Padding);
      Assert.Equal(new Padding(20, 0, 20, 0), Campo<Control>(form, "pnlCabecalho").Padding);
      Assert.Equal(new Padding(0, 21, 0, 0), Campo<Control>(form, "flpBotoesTopo").Padding);
      Assert.Equal(form.LogicalToDeviceUnits(76), Campo<Control>(form, "pnlCabecalho").Height);
      Assert.Equal(form.LogicalToDeviceUnits(62), Campo<Control>(form, "pnlRodape").Height);
      Assert.Equal("Segoe UI Semibold", Campo<Control>(form, "lblTitulo").Font.Name);
      Assert.Equal(15f, Campo<Control>(form, "lblTitulo").Font.Size);
    });
  }

  [Fact]
  public void Botoes_e_filtros_na_ordem_e_com_os_textos_originais()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      Assert.Equal(new[] { "btnDefeito", "btnClientes", "btnConfig", "btnNova" }, Filhos(form, "flpBotoesTopo"));
      Assert.Equal(new[] { "Registrar defeito", "Clientes", "Configurações", "+ Nova evidência" }, Campo<Control>(form, "flpBotoesTopo").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnNova").Margin);
      Assert.Equal(new[] { "btnRevisao", "btnRetomar", "btnNovoCenario", "btnGerar", "btnAbrirDoc", "btnAbrirPasta" }, Filhos(form, "flpAcoes"));
      Assert.Equal(new[] { "Abrir revisão", "Evidenciar", "Novo cenário", "Gerar documento ▾", "Abrir documento", "Abrir pasta" }, Campo<Control>(form, "flpAcoes").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(new[] { "btnExcluir" }, Filhos(form, "flpAcoesPerigo"));
      Assert.Equal(DockStyle.Right, Campo<Control>(form, "flpAcoesPerigo").Dock);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnExcluir").Margin);
      Assert.Equal(new[] { "rotCliente", "cboCliente", "rotProjeto", "cboProjeto", "rotStatus", "cboStatus", "rotResultado", "cboResultado" }, Filhos(form, "flpCombos"));
      Assert.Equal(new[] { 170, 170, 150, 120 }.Select(form.LogicalToDeviceUnits), new[] { "cboCliente", "cboProjeto", "cboStatus", "cboResultado" }.Select(n => Campo<Control>(form, n).Width));
      foreach (var n in new[] { "cboCliente", "cboProjeto", "cboStatus", "cboResultado" })
      {
        Assert.Equal(ComboBoxStyle.DropDownList, Campo<ComboBox>(form, n).DropDownStyle);
        Assert.Equal(new Padding(0, 0, 14, 0), Campo<Control>(form, n).Margin);
      }
      Assert.Equal(new[] { "txtBusca", "chkAgrupar", "btnLimpar", "lblMostrando" }, Filhos(form, "flpBusca"));
      Assert.Equal("Buscar...", Campo<TextBox>(form, "txtBusca").PlaceholderText);
      Assert.Equal(form.LogicalToDeviceUnits(170), Campo<Control>(form, "txtBusca").Width);
      Assert.Equal("Agrupar por cliente/projeto", Campo<Control>(form, "chkAgrupar").Text);
      Assert.Equal(new Padding(0, 4, 14, 0), Campo<Control>(form, "chkAgrupar").Margin);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnLimpar").Margin);
      Assert.Equal(new Padding(14, 6, 0, 0), Campo<Control>(form, "lblMostrando").Margin);
      Assert.Equal(300, Campo<System.Windows.Forms.Timer>(form, "timerBusca").Interval);
    });
  }

  [Fact]
  public void Lista_tem_as_mesmas_colunas_e_indices_e_a_coluna_do_cenario()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      var lista = Campo<ListView>(form, "lista");
      Assert.Equal(new[] { "Tarefa", "Cliente", "Projeto", "Título", "Cenário", "Início", "Prints", "Resultado", "Status", "Defeitos" }, lista.Columns.Cast<ColumnHeader>().Select(c => c.Text));
      Assert.Equal(new[] { 110, 80, 100, 150, 160, 140, 60, 115, 90, 75 }.Select(form.LogicalToDeviceUnits), lista.Columns.Cast<ColumnHeader>().Select(c => c.Width));
      var constante = typeof(MainForm).GetField("ColunaCenario", BindingFlags.Static | BindingFlags.NonPublic)!;
      Assert.Equal(4, constante.GetRawConstantValue());
      Assert.Equal("Cenário", lista.Columns[4].Text);
      Assert.Equal("Defeitos", lista.Columns[^1].Text);
      Assert.Equal(DockStyle.Fill, lista.Dock);
      Assert.Equal(View.Details, lista.View);
      Assert.True(lista.FullRowSelect);
      Assert.False(lista.MultiSelect);
      Assert.False(lista.HideSelection);
      Assert.False(lista.GridLines);
      Assert.Same(Campo<ContextMenuStrip>(form, "menuLista"), lista.ContextMenuStrip);
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "lblVazio").Dock);
      Assert.Equal("Nenhuma evidência ainda.\nClique em \"Nova evidência\" para começar.", Campo<Control>(form, "lblVazio").Text);
      Assert.Equal(new[] { "lblVazio", "lista" }, Filhos(form, "crtLista"));   // o vazio fica na frente
    });
  }

  [Fact]
  public void Menus_tem_os_itens_originais_na_ordem()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      Assert.Equal(new[] { "Abrir revisão", "Evidenciar", "Novo cenário", "Gerar documento", "Gerar documento da tarefa", "Registrar defeito", "Abrir documento", "Abrir pasta", "Excluir" },
        Campo<ContextMenuStrip>(form, "menuLista").Items.Cast<ToolStripItem>().Select(i => i.Text));
      Assert.Equal(new[] { "Documento desta evidência", "Documento da tarefa (vários cenários)..." },
        Campo<ContextMenuStrip>(form, "menuGerar").Items.Cast<ToolStripItem>().Select(i => i.Text));
    });
  }

  [Fact]
  public void Sem_selecao_so_o_botao_nova_evidencia_fica_habilitado()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      typeof(MainForm).GetMethod("AtualizarBotoes", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form, null);
      foreach (var n in new[] { "btnRevisao", "btnRetomar", "btnNovoCenario", "btnGerar", "btnDefeito", "btnAbrirDoc", "btnAbrirPasta", "btnExcluir" })
        Assert.False(Campo<Control>(form, n).Enabled, n);
      Assert.True(Campo<Control>(form, "btnNova").Enabled);
      Assert.True(Campo<Control>(form, "btnConfig").Enabled);
    });
  }

  [Fact]
  public void Construir_nao_inicializa_nem_toca_em_disco()
  {
    Sta.Executar(() =>
    {
      using var form = new MainForm();
      Assert.False((bool)typeof(MainForm).GetField("_inicializado", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!);
      Assert.True(typeof(MainForm).GetMethod("Inicializar")!.IsPublic);   // o shell chama de forma idempotente
    });
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema() => DesignerEstilo.SemLambdaLacoOuTema(Tela);

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer() => DesignerEstilo.SoComandosConhecidos(Tela);

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components() =>
    DesignerEstilo.DeclaraCamposNoFimEDispose(Tela, Controles.Select(c => c.Nome));
}
