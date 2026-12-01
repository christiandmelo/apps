using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o CabecalhoSessaoPanel (UserControl + .Designer.cs) monta os controles esperados, mantém o layout e o
/// comportamento do painel original (TableLayoutPanel montado em código) e segue o estilo que o Designer do Visual Studio entende.
/// Usa pasta temporária, nunca os dados reais.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class CabecalhoSessaoPanelDesignerTests : IDisposable
{
  private const string Tela = "CabecalhoSessaoPanel";
  private readonly PastaCompartilhadaTemporaria _pasta = new();

  public void Dispose() => _pasta.Dispose();

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("tblCampos", typeof(TableLayoutPanel)),
    ("rotTarefa", typeof(Rotulo)), ("pnlTarefa", typeof(Panel)), ("txtTarefa", typeof(CampoTexto)), ("pnlEspacoJira", typeof(Panel)), ("btnJira", typeof(BotaoSecundario)),
    ("rotCliente", typeof(Rotulo)), ("pnlCliente", typeof(Panel)), ("cboCliente", typeof(CampoCombo)), ("rotDicaCliente", typeof(RotuloSecundario)),
    ("rotProjeto", typeof(Rotulo)), ("pnlProjeto", typeof(Panel)), ("cboProjeto", typeof(CampoCombo)), ("rotDicaProjeto", typeof(RotuloSecundario)),
    ("rotTitulo", typeof(Rotulo)), ("txtTitulo", typeof(CampoTexto)),
    ("rotRequisito", typeof(Rotulo)), ("txtRequisito", typeof(CampoTexto)),
    ("rotCenario", typeof(Rotulo)), ("txtCenario", typeof(CampoTexto)),
    ("rotAmbiente", typeof(Rotulo)), ("cboAmbiente", typeof(CampoCombo)),
    ("rotTestador", typeof(Rotulo)), ("txtTestador", typeof(CampoTexto)),
    ("rotEtapas", typeof(Rotulo)), ("txtEtapas", typeof(CampoTexto)),
  };

  // rótulo e campo de cada linha, na ordem de tab do painel original (rótulo, campo, linha a linha)
  private static readonly (string Rotulo, string Campo)[] Linhas =
  {
    ("rotTarefa", "pnlTarefa"), ("rotCliente", "pnlCliente"), ("rotProjeto", "pnlProjeto"), ("rotTitulo", "txtTitulo"),
    ("rotRequisito", "txtRequisito"), ("rotCenario", "txtCenario"), ("rotAmbiente", "cboAmbiente"), ("rotTestador", "txtTestador"),
    ("rotEtapas", "txtEtapas"),
  };

  private static T Campo<T>(object painel, string nome) => (T)DesignerEstilo.Campo(painel, nome)!;

  private static SessaoEvidencia Sessao() => new()
  {
    Id = "s1", Tarefa = "ABC-1", Titulo = "Título", Requisito = "Requisito", Cenario = "Cenário", Ambiente = "Homologação",
    Testador = "QA", Etapas = new List<string> { "Antes", "Resultado" }, EtapaAtual = "Antes",
  };

  [Fact]
  public void Tem_construtor_sem_parametros_e_e_um_UserControl()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      Assert.IsAssignableFrom<UserControl>(painel);
      Assert.Contains(typeof(CabecalhoSessaoPanel).GetConstructors(), c => c.GetParameters().Length == 0);
      Assert.True(painel.ComEtapas);
    });
  }

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      DesignerEstilo.Controles(painel, Controles);
    });
  }

  [Fact]
  public void Tabela_tem_as_colunas_linhas_e_celulas_do_layout_original()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      var tabela = Campo<TableLayoutPanel>(painel, "tblCampos");
      Assert.Equal(2, tabela.ColumnCount);
      Assert.Equal(9, tabela.RowCount);
      Assert.Equal(new[] { 150F, 100F }, tabela.ColumnStyles.Cast<ColumnStyle>().Select(c => c.Width));
      Assert.Equal(new[] { SizeType.Absolute, SizeType.Percent }, tabela.ColumnStyles.Cast<ColumnStyle>().Select(c => c.SizeType));
      // linhas 0..7 fixas (altura do campo + 10); a das etapas se ajusta ao campo (74 + margens = 80) e some com ele
      Assert.Equal(new[] { 36F, 36F, 36F, 36F, 76F, 76F, 36F, 36F }, tabela.RowStyles.Cast<RowStyle>().Take(8).Select(r => r.Height));
      Assert.All(tabela.RowStyles.Cast<RowStyle>().Take(8), r => Assert.Equal(SizeType.Absolute, r.SizeType));
      Assert.Equal(SizeType.AutoSize, tabela.RowStyles[8].SizeType);
      Assert.Equal(DockStyle.Top, tabela.Dock);
      Assert.True(tabela.AutoSize);

      for (var linha = 0; linha < Linhas.Length; linha++)
      {
        Assert.Equal(new TableLayoutPanelCellPosition(0, linha), tabela.GetPositionFromControl(Campo<Control>(painel, Linhas[linha].Rotulo)));
        Assert.Equal(new TableLayoutPanelCellPosition(1, linha), tabela.GetPositionFromControl(Campo<Control>(painel, Linhas[linha].Campo)));
      }
      // ordem de tab = ordem do layout original
      var porTab = tabela.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name);
      Assert.Equal(Linhas.SelectMany(l => new[] { l.Rotulo, l.Campo }), porTab);
    });
  }

  [Fact]
  public void Rotulos_e_campos_mantem_as_propriedades_do_painel_original()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      foreach (var (rotulo, _) in Linhas)
      {
        var r = Campo<Label>(painel, rotulo);
        Assert.False(r.AutoSize);
        Assert.Equal(DockStyle.Fill, r.Dock);
      }
      // linhas altas (dica ou multilinha): rótulo no topo com 8 px de respiro; as baixas ficam centralizadas
      foreach (var nome in new[] { "rotCliente", "rotProjeto", "rotRequisito", "rotCenario", "rotEtapas" })
      {
        Assert.Equal(ContentAlignment.TopLeft, Campo<Label>(painel, nome).TextAlign);
        Assert.Equal(new Padding(0, 8, 0, 0), Campo<Label>(painel, nome).Padding);
      }
      foreach (var nome in new[] { "rotTarefa", "rotTitulo", "rotAmbiente", "rotTestador" })
        Assert.Equal(ContentAlignment.MiddleLeft, Campo<Label>(painel, nome).TextAlign);
      Assert.Equal(new[] { "Tarefa *", "Cliente", "Projeto", "Título", "Requisito", "Cenário / Pré-condições", "Ambiente", "Testador", "Etapas (uma por linha)" },
        Linhas.Select(l => Campo<Label>(painel, l.Rotulo).Text));

      foreach (var nome in new[] { "txtRequisito", "txtCenario", "txtEtapas" })
      {
        var t = Campo<TextBox>(painel, nome);
        Assert.True(t.Multiline);
        Assert.True(t.AcceptsReturn);
        Assert.Equal(ScrollBars.None, t.ScrollBars);
        Assert.Equal(DockStyle.Fill, t.Dock);
      }
      foreach (var nome in new[] { "cboCliente", "cboProjeto" })
      {
        var c = Campo<ComboBox>(painel, nome);
        Assert.Equal(ComboBoxStyle.DropDown, c.DropDownStyle);
        Assert.Equal(AutoCompleteMode.SuggestAppend, c.AutoCompleteMode);
        Assert.Equal(AutoCompleteSource.ListItems, c.AutoCompleteSource);
        Assert.Equal(DockStyle.Top, c.Dock);   // a dica fica embaixo do combo
      }
      Assert.Equal(DockStyle.Fill, Campo<Control>(painel, "cboAmbiente").Dock);
      foreach (var nome in new[] { "rotDicaCliente", "rotDicaProjeto" })
      {
        var d = Campo<Label>(painel, nome);
        Assert.Equal("(novo, será criado)", d.Text);
        Assert.Equal(DockStyle.Bottom, d.Dock);
        Assert.Equal(new Padding(0, 2, 0, 0), d.Padding);
        Assert.Equal(Tema.TextoSecundario, d.ForeColor);
        Assert.False(d.Visible);
      }
    });
  }

  [Fact]
  public void Campo_tarefa_tem_o_botao_Buscar_no_Jira_com_tamanho_fixo_e_a_fonte_regular()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      var botao = Campo<Button>(painel, "btnJira");
      Assert.Equal("Buscar no Jira", botao.Text);
      Assert.Equal(DockStyle.Right, botao.Dock);
      Assert.False(botao.AutoSize);
      Assert.Equal(Size.Empty, botao.MinimumSize);
      Assert.Equal(Padding.Empty, botao.Padding);
      Assert.Equal(Padding.Empty, botao.Margin);
      Assert.Equal(new Size(124, 30), botao.Size);
      Assert.Equal(Tema.Fonte, botao.Font);
      Assert.True(botao.UseCompatibleTextRendering);
      var pnl = Campo<Control>(painel, "pnlTarefa");
      Assert.Equal(new[] { "txtTarefa", "pnlEspacoJira", "btnJira" }, pnl.Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(DockStyle.Right, Campo<Control>(painel, "pnlEspacoJira").Dock);
      Assert.Equal(8, Campo<Control>(painel, "pnlEspacoJira").Width);
    });
  }

  [Fact]
  public void Botao_do_Jira_so_aparece_com_o_Jira_configurado()
  {
    Sta.Executar(() =>
    {
      using (var semJira = new CabecalhoSessaoPanel())
      {
        Assert.False(Campo<Control>(semJira, "btnJira").Visible);
        Assert.False(Campo<Control>(semJira, "pnlEspacoJira").Visible);
      }
      PastaCompartilhadaTemporaria.ConfigurarJiraDeMentira();
      using var comJira = new CabecalhoSessaoPanel();
      // Visible só devolve true com o painel dentro de uma tela visível: confere o estado pedido pelo construtor
      comJira.CreateControl();
      Assert.True(Campo<Control>(comJira, "btnJira").Visible);
      Assert.True(Campo<Control>(comJira, "pnlEspacoJira").Visible);
    });
  }

  [Fact]
  public void Enter_na_tarefa_nao_e_engolido_quando_o_botao_do_Jira_esta_oculto()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      var tecla = new KeyEventArgs(Keys.Enter);
      typeof(CabecalhoSessaoPanel).GetMethod("txtTarefa_KeyDown", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .Invoke(painel, new object?[] { null, tecla });
      Assert.False(tecla.SuppressKeyPress);
      Assert.False(tecla.Handled);
    });
  }

  [Fact]
  public void ComEtapas_esconde_o_campo_de_etapas_e_Aplicar_nao_mexe_nelas()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel { ComEtapas = false };
      Assert.False(Campo<Control>(painel, "txtEtapas").Visible);
      Assert.False(Campo<Control>(painel, "rotEtapas").Visible);
      var sessao = Sessao();
      painel.Carregar(sessao, new[] { "Homologação" });
      Campo<TextBox>(painel, "txtEtapas").Text = "Outra";
      var destino = Sessao();
      painel.Aplicar(destino);
      Assert.Equal(new[] { "Antes", "Resultado" }, destino.Etapas);   // sem o campo, as etapas da sessão ficam como estão
    });
  }

  [Fact]
  public void Carregar_e_Aplicar_levam_os_campos_para_a_sessao_e_de_volta()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      painel.Carregar(Sessao(), new[] { "Homologação", "Produção" });
      Assert.Equal("ABC-1", painel.Tarefa);
      Assert.Equal("Título", Campo<TextBox>(painel, "txtTitulo").Text);
      Assert.Equal("Requisito", Campo<TextBox>(painel, "txtRequisito").Text);
      Assert.Equal("Cenário", Campo<TextBox>(painel, "txtCenario").Text);
      Assert.Equal("Homologação", Campo<ComboBox>(painel, "cboAmbiente").Text);
      Assert.Equal(new[] { "Homologação", "Produção" }, Campo<ComboBox>(painel, "cboAmbiente").Items.Cast<string>());
      Assert.Equal("QA", Campo<TextBox>(painel, "txtTestador").Text);
      Assert.Equal("Antes" + Environment.NewLine + "Resultado", Campo<TextBox>(painel, "txtEtapas").Text);
      Assert.Equal("", painel.JiraChave);
      Assert.True(painel.UsarPassosComoEtapas);

      Campo<TextBox>(painel, "txtTarefa").Text = "  XYZ-9 ";
      Campo<TextBox>(painel, "txtEtapas").Text = "A" + Environment.NewLine + "  " + Environment.NewLine + "B" + Environment.NewLine + "A";
      var destino = Sessao();
      painel.Aplicar(destino);
      Assert.Equal("XYZ-9", destino.Tarefa);
      Assert.Equal(new[] { "A", "B" }, destino.Etapas);   // sem linhas vazias nem repetidas
      Assert.Equal("A", destino.EtapaAtual);              // a etapa atual saiu da lista: vai para a primeira

      Campo<TextBox>(painel, "txtEtapas").Text = "";
      painel.Aplicar(destino);
      Assert.Equal(new[] { "Evidências" }, destino.Etapas);
    });
  }

  [Fact]
  public void Cliente_novo_mostra_a_dica_e_aumenta_a_linha_e_apagar_volta_ao_normal()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      painel.Carregar(Sessao(), Array.Empty<string>());
      var tabela = Campo<TableLayoutPanel>(painel, "tblCampos");
      var normal = painel.LogicalToDeviceUnits(36);
      var comDica = painel.LogicalToDeviceUnits(54);
      Assert.Equal(normal, (int)tabela.RowStyles[1].Height);
      Assert.Equal(normal, (int)tabela.RowStyles[2].Height);
      Assert.False(Campo<Control>(painel, "cboProjeto").Enabled);   // sem cliente, o projeto fica desabilitado

      Campo<ComboBox>(painel, "cboCliente").Text = "Cliente novo";
      Assert.True(Campo<Control>(painel, "cboProjeto").Enabled);
      Assert.Equal(comDica, (int)tabela.RowStyles[1].Height);
      Assert.Equal(normal, (int)tabela.RowStyles[2].Height);        // projeto ainda vazio: sem dica
      Campo<ComboBox>(painel, "cboProjeto").Text = "Projeto novo";
      Assert.Equal(comDica, (int)tabela.RowStyles[2].Height);

      Campo<ComboBox>(painel, "cboCliente").Text = "";
      Assert.Equal(normal, (int)tabela.RowStyles[1].Height);
      Assert.Equal(normal, (int)tabela.RowStyles[2].Height);
      Assert.False(Campo<Control>(painel, "cboProjeto").Enabled);
    });
  }

  [Fact]
  public void Cliente_do_catalogo_nao_mostra_a_dica()
  {
    Sta.Executar(() =>
    {
      CatalogoClientesParaTeste();
      using var painel = new CabecalhoSessaoPanel();
      painel.Carregar(Sessao(), Array.Empty<string>());
      var tabela = Campo<TableLayoutPanel>(painel, "tblCampos");
      Campo<ComboBox>(painel, "cboCliente").Text = "Cliente existente";
      Assert.Equal(painel.LogicalToDeviceUnits(36), (int)tabela.RowStyles[1].Height);
      Assert.Equal(new[] { "Projeto existente" }, Campo<ComboBox>(painel, "cboProjeto").Items.Cast<string>());
      Campo<ComboBox>(painel, "cboProjeto").Text = "Projeto existente";
      Assert.Equal(painel.LogicalToDeviceUnits(36), (int)tabela.RowStyles[2].Height);
      Campo<ComboBox>(painel, "cboProjeto").Text = "Projeto que não existe";
      Assert.Equal(painel.LogicalToDeviceUnits(54), (int)tabela.RowStyles[2].Height);
    });
  }

  private static void CatalogoClientesParaTeste()
  {
    var cliente = AppsCm.Compartilhado.CatalogoClientes.ObterOuCriarCliente("Cliente existente", "teste");
    AppsCm.Compartilhado.CatalogoClientes.ObterOuCriarProjeto(cliente.Id, "Projeto existente", "teste");
  }

  [Fact]
  public void Altura_preferida_acompanha_a_soma_das_linhas_e_cresce_com_a_dica()
  {
    Sta.Executar(() =>
    {
      using var painel = new CabecalhoSessaoPanel();
      painel.Carregar(Sessao(), Array.Empty<string>());
      var semDica = painel.GetPreferredSize(new Size(600, 0)).Height;
      Assert.Equal(painel.LogicalToDeviceUnits(448), semDica);   // 36*6 + 76*2 + 80 (soma das linhas do layout original, com as etapas)
      Campo<ComboBox>(painel, "cboCliente").Text = "Cliente novo";
      Assert.Equal(semDica + painel.LogicalToDeviceUnits(18), painel.GetPreferredSize(new Size(600, 0)).Height);
    });
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema() => DesignerEstilo.SemLambdaLacoOuTema(Tela);

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer() => DesignerEstilo.SoComandosConhecidos(Tela);

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components()
  {
    var texto = DesignerEstilo.Designer(Tela);
    Assert.Contains("private System.ComponentModel.IContainer components = null;", texto);
    Assert.Contains("protected override void Dispose(bool disposing)", texto);
    Assert.Contains("components.Dispose();", texto);
    // painel dentro de uma tela que já escala por DPI: ele herda a escala (não escala duas vezes)
    Assert.Contains("this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;", texto);
    var campos = texto[texto.IndexOf("#endregion", StringComparison.Ordinal)..];
    foreach (var (nome, _) in Controles) Assert.Contains($" {nome};", campos);
  }
}
