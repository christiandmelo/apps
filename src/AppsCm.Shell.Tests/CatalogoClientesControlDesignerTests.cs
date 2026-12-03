using AppsCm.Compartilhado;
using AppsCm.Compartilhado.UI;
using AppsCm.Visual;
using Xunit;

namespace AppsCm.Shell.Tests;

/// <summary>Confere o cadastro de clientes e projetos compartilhado (CatalogoClientesControl e CatalogoClientesForm): controles do designer, botões,
/// atualização automática pelo CatalogoClientes.Alterado e o "criado por" de cada app. Usa pasta compartilhada temporária: nunca lê nem grava o clientes.json real.</summary>
[Collection("PastaCompartilhada")]
public sealed class CatalogoClientesControlDesignerTests : IDisposable
{
  private const string Controle = "CatalogoClientesControl";
  private const string Janela = "CatalogoClientesForm";
  private readonly PastaCompartilhadaTemporaria _pasta = new();

  public void Dispose() => _pasta.Dispose();

  private static readonly (string Nome, Type Tipo)[] ControlesDoControle =
  {
    ("crtArvore", typeof(Cartao)), ("arvore", typeof(TreeView)), ("flpAcoesCliente", typeof(FlowLayoutPanel)),
    ("btnNovoCliente", typeof(BotaoPrimario)), ("btnNovoProjeto", typeof(BotaoSecundario)), ("btnRenomear", typeof(BotaoSecundario)),
    ("btnChaveJira", typeof(BotaoSecundario)), ("btnAlternarAtivo", typeof(BotaoPerigo)), ("pnlTopo", typeof(Panel)),
    ("txtFiltroCliente", typeof(CampoTexto)), ("chkMostrarInativos", typeof(CheckBox)), ("lblAvisoCatalogo", typeof(Label)),
  };

  private static readonly (string Nome, Type Tipo)[] ControlesDaJanela =
  {
    ("pnlCorpo", typeof(Panel)), ("catalogo", typeof(CatalogoClientesControl)), ("pnlRodape", typeof(FaixaComBorda)),
    ("flpBotoes", typeof(FlowLayoutPanel)), ("btnFechar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private static IEnumerable<string> Filhos(object form, string painel) => Campo<Control>(form, painel).Controls.Cast<Control>().Select(c => c.Name);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var controle = new CatalogoClientesControl();
      DesignerEstilo.Controles(controle, ControlesDoControle);
      using var janela = new CatalogoClientesForm();
      DesignerEstilo.Controles(janela, ControlesDaJanela);
    });
  }

  [Fact]
  public void Filtro_arvore_e_botoes_na_ordem_original()
  {
    Sta.Executar(() =>
    {
      using var controle = new CatalogoClientesControl();
      Assert.Equal(new[] { "crtArvore", "flpAcoesCliente", "pnlTopo", "lblAvisoCatalogo" }, controle.Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new Padding(8), controle.Padding);
      Assert.Equal(new[] { "btnNovoCliente", "btnNovoProjeto", "btnRenomear", "btnChaveJira", "btnAlternarAtivo" }, Filhos(controle, "flpAcoesCliente"));
      Assert.Equal(new[] { "Novo cliente", "Novo projeto", "Renomear", "Chave do Jira", "Desativar" },
        Campo<Control>(controle, "flpAcoesCliente").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(DockStyle.Bottom, Campo<Control>(controle, "flpAcoesCliente").Dock);
      Assert.Equal(new Padding(0, 10, 0, 0), Campo<Control>(controle, "flpAcoesCliente").Padding);
      Assert.Equal(new[] { "txtFiltroCliente", "chkMostrarInativos" }, Filhos(controle, "pnlTopo"));
      Assert.Equal(DockStyle.Top, Campo<Control>(controle, "pnlTopo").Dock);
      Assert.Equal("Filtrar por cliente", Campo<TextBox>(controle, "txtFiltroCliente").PlaceholderText);
      Assert.Equal("Mostrar inativos", Campo<Control>(controle, "chkMostrarInativos").Text);
      var arvore = Campo<TreeView>(controle, "arvore");
      Assert.Equal(BorderStyle.None, arvore.BorderStyle);
      Assert.False(arvore.HideSelection);
      Assert.Equal(26, arvore.ItemHeight);
      Assert.False(arvore.ShowLines);
      Assert.Equal(DockStyle.Fill, arvore.Dock);
      Assert.Equal(DockStyle.Top, Campo<Control>(controle, "lblAvisoCatalogo").Dock);
      Assert.Equal(new Size(700, 0), Campo<Control>(controle, "lblAvisoCatalogo").MaximumSize);
      Assert.Equal(Tema.Alerta, Campo<Control>(controle, "lblAvisoCatalogo").ForeColor);
    });
  }

  [Fact]
  public void Sem_clientes_so_o_novo_cliente_fica_habilitado()
  {
    Sta.Executar(() =>
    {
      using var controle = new CatalogoClientesControl();
      Assert.True(Campo<Control>(controle, "btnNovoCliente").Enabled);
      foreach (var n in new[] { "btnNovoProjeto", "btnRenomear", "btnChaveJira", "btnAlternarAtivo" })
        Assert.False(Campo<Control>(controle, n).Enabled, n);
      Assert.Empty(Campo<TreeView>(controle, "arvore").Nodes);
    });
  }

  [Fact]
  public void Carrega_a_arvore_com_criado_por_o_filtro_e_os_inativos()
  {
    Sta.Executar(() =>
    {
      var cliente = CatalogoClientes.ObterOuCriarCliente("Alfa", "test-evidence");
      CatalogoClientes.ObterOuCriarProjeto(cliente.Id, "Financeiro", "shell", "FIN");
      var outro = CatalogoClientes.ObterOuCriarCliente("Beta", "shell");
      CatalogoClientes.Desativar(outro.Id);

      using var janela = JanelaDeTeste.MostrarForaDaTela(new CatalogoClientesForm());   // com a janela criada a seleção dispara o AfterSelect
      var controle = Campo<CatalogoClientesControl>(janela, "catalogo");
      var arvore = Campo<TreeView>(controle, "arvore");
      Assert.Equal(new[] { "Alfa   (criado por test-evidence)" }, arvore.Nodes.Cast<TreeNode>().Select(n => n.Text));
      Assert.Equal(new[] { "Financeiro  [FIN]   (criado por shell)" }, arvore.Nodes[0].Nodes.Cast<TreeNode>().Select(n => n.Text));

      Campo<CheckBox>(controle, "chkMostrarInativos").Checked = true;
      Assert.Equal(2, arvore.Nodes.Count);
      Campo<TextBox>(controle, "txtFiltroCliente").Text = "bet";   // sem diferenciar maiúsculas
      Assert.Equal(new[] { "Beta   (criado por shell)" }, arvore.Nodes.Cast<TreeNode>().Select(n => n.Text));
      arvore.SelectedNode = arvore.Nodes[0];
      Assert.Equal("Reativar", Campo<Control>(controle, "btnAlternarAtivo").Text);   // o cliente selecionado está inativo
      Assert.False(Campo<Control>(controle, "btnChaveJira").Enabled);                // chave do Jira só para projeto
    });
  }

  [Fact]
  public void CriadoPor_padrao_e_shell_e_a_janela_repassa_o_do_app()
  {
    Sta.Executar(() =>
    {
      using var controle = new CatalogoClientesControl();
      Assert.Equal("shell", controle.CriadoPor);
      using var padrao = new CatalogoClientesForm();
      Assert.Equal("shell", Campo<CatalogoClientesControl>(padrao, "catalogo").CriadoPor);
      using var doApp = new CatalogoClientesForm("test-evidence");
      Assert.Equal("test-evidence", Campo<CatalogoClientesControl>(doApp, "catalogo").CriadoPor);
    });
  }

  [Fact]
  public void Atualiza_sozinho_quando_o_catalogo_muda_por_fora()
  {
    Sta.Executar(() =>
    {
      using var janela = JanelaDeTeste.MostrarForaDaTela(new CatalogoClientesForm("test-evidence"));
      var arvore = Campo<TreeView>(Campo<CatalogoClientesControl>(janela, "catalogo"), "arvore");
      Assert.Empty(arvore.Nodes);

      CatalogoClientes.ObterOuCriarCliente("Gama", "outro-app");
      var limite = DateTime.UtcNow.AddSeconds(8);
      while (arvore.Nodes.Count == 0 && DateTime.UtcNow < limite)
      {
        Application.DoEvents();
        Thread.Sleep(50);
      }
      Assert.Equal(new[] { "Gama   (criado por outro-app)" }, arvore.Nodes.Cast<TreeNode>().Select(n => n.Text));
    });
  }

  [Fact]
  public void Recarregar_continua_usando_BeginInvoke_com_lambda()
  {
    // o grupo de métodos viraria um delegate de 2 parâmetros opcionais e quebraria o BeginInvoke sem argumentos (bug já ocorrido)
    var fonte = File.ReadAllText(Path.Combine(RaizDoProjeto(), "CatalogoClientesControl.cs"));
    Assert.Contains("BeginInvoke(() => Recarregar())", fonte);
    Assert.Contains("class EntradaTexto", fonte);   // o diálogo de nomes acompanha o controle
  }

  private static string RaizDoProjeto()
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AppsCm.Compartilhado.UI", "CatalogoClientesControl.cs"))) dir = dir.Parent;
    Assert.NotNull(dir);
    return Path.Combine(dir.FullName, "AppsCm.Compartilhado.UI");
  }

  [Fact]
  public void Janela_tem_Fechar_como_Cancel_e_o_controle_ocupa_o_corpo()
  {
    Sta.Executar(() =>
    {
      using var form = new CatalogoClientesForm();
      Assert.IsAssignableFrom<FormTema>(form);
      Assert.Equal("Clientes e projetos", form.Text);
      Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
      Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
      Assert.False(form.MaximizeBox);
      Assert.False(form.MinimizeBox);
      Assert.False(form.ShowInTaskbar);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Same(Campo<Button>(form, "btnFechar"), form.CancelButton);
      Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnFechar").DialogResult);
      Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "catalogo").Dock);
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
    });
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Theory]
  [InlineData(Controle)]
  [InlineData(Janela)]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema(string tela) => DesignerEstilo.SemLambdaLacoOuTema(tela);

  [Theory]
  [InlineData(Controle)]
  [InlineData(Janela)]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer(string tela) => DesignerEstilo.SoComandosConhecidos(tela);

  [Fact]
  public void Designer_da_janela_declara_os_campos_no_fim_e_o_Dispose_com_components() =>
    DesignerEstilo.DeclaraCamposNoFimEDispose(Janela, ControlesDaJanela.Select(c => c.Nome));

  [Fact]
  public void Designer_do_controle_declara_os_campos_no_fim_e_o_Dispose_com_components()
  {
    var texto = DesignerEstilo.Designer(Controle);
    Assert.Contains("private System.ComponentModel.IContainer components = null;", texto);
    Assert.Contains("components.Dispose();", texto);
    Assert.Contains("this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;", texto);
    var declarados = texto[texto.IndexOf("#endregion", StringComparison.Ordinal)..];
    foreach (var (nome, _) in ControlesDoControle) Assert.Contains($" {nome};", declarados);
  }
}
