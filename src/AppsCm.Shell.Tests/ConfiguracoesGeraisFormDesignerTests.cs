using System.Reflection;
using AppsCm.Visual;
using Xunit;

namespace AppsCm.Shell.Tests;

/// <summary>Confere que o ConfiguracoesGeraisForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.
/// Usa uma pasta compartilhada temporária (APPSCM_PASTA_COMPARTILHADA): nunca lê nem grava o jira.json e o clientes.json reais.</summary>
[Collection("PastaCompartilhada")]
public sealed class ConfiguracoesGeraisFormDesignerTests : IDisposable
{
  private const string Tela = "ConfiguracoesGeraisForm";
  private readonly PastaCompartilhadaTemporaria _pasta = new();

  public void Dispose() => _pasta.Dispose();

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("abas", typeof(AbasTema)), ("tabClientes", typeof(TabPage)), ("tabJira", typeof(TabPage)),
    ("pnlClientes", typeof(Panel)), ("crtArvore", typeof(Cartao)), ("arvore", typeof(TreeView)), ("flpAcoesCliente", typeof(FlowLayoutPanel)),
    ("btnNovoCliente", typeof(BotaoPrimario)), ("btnNovoProjeto", typeof(BotaoSecundario)), ("btnRenomear", typeof(BotaoSecundario)),
    ("btnChaveJira", typeof(BotaoSecundario)), ("btnAlternarAtivo", typeof(BotaoPerigo)), ("pnlTopo", typeof(Panel)),
    ("txtFiltroCliente", typeof(CampoTexto)), ("chkMostrarInativos", typeof(CheckBox)), ("lblAvisoCatalogo", typeof(Label)),
    ("pnlJira", typeof(Panel)), ("flpTeste", typeof(FlowLayoutPanel)), ("btnTestar", typeof(BotaoSecundario)), ("lblResultadoTeste", typeof(Label)),
    ("tblJira", typeof(TableLayoutPanel)), ("rotUrl", typeof(Rotulo)), ("txtUrl", typeof(CampoTexto)), ("rotToken", typeof(Rotulo)), ("txtToken", typeof(CampoTexto)),
    ("rotHeaders", typeof(Rotulo)), ("txtHeaders", typeof(CampoTexto)), ("rotTimeout", typeof(Rotulo)), ("numTimeout", typeof(NumericUpDown)),
    ("rotSsl", typeof(Rotulo)), ("chkVerificarSsl", typeof(CheckBox)), ("lblAvisoJira", typeof(Label)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)), ("btnSalvar", typeof(BotaoPrimario)), ("btnFechar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private static IEnumerable<string> Filhos(object form, string painel) => Campo<Control>(form, painel).Controls.Cast<Control>().Select(c => c.Name);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      DesignerEstilo.Controles(form, Controles);
    });
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      Assert.IsAssignableFrom<FormTema>(form);
      Assert.Equal("Configurações gerais", form.Text);
      Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
      Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
      Assert.False(form.MaximizeBox);
      Assert.False(form.MinimizeBox);
      Assert.False(form.ShowInTaskbar);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(780, 540)), form.ClientSize);
      Assert.Null(form.AcceptButton);
      Assert.Same(Campo<Button>(form, "btnFechar"), form.CancelButton);
      Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnFechar").DialogResult);
      Assert.Equal(new[] { "btnSalvar", "btnFechar" }, Filhos(form, "flpBotoes"));
      Assert.Equal(FlowDirection.RightToLeft, Campo<FlowLayoutPanel>(form, "flpBotoes").FlowDirection);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnSalvar").Margin);
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
      Assert.Equal(new Padding(20, 14, 20, 0), Campo<Control>(form, "pnlRodape").Padding);
      Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().Select(c => c.Name));
    });
  }

  [Fact]
  public void Aba_Clientes_vem_primeiro_e_o_rodape_acompanha_a_aba()
  {
    Sta.Executar(() =>
    {
      using var form = JanelaDeTeste.MostrarForaDaTela(new ConfiguracoesGeraisForm());
      var abas = Campo<TabControl>(form, "abas");
      Assert.Equal(new[] { "Clientes e projetos", "Jira" }, abas.TabPages.Cast<TabPage>().Select(p => p.Text));
      Assert.Same(Campo<TabPage>(form, "tabClientes"), abas.SelectedTab);
      var salvar = Campo<Control>(form, "btnSalvar");
      Assert.False(salvar.Visible);   // "Salvar Jira" só aparece na aba Jira
      abas.SelectedTab = Campo<TabPage>(form, "tabJira");
      Application.DoEvents();
      Assert.True(salvar.Visible);
      abas.SelectedTab = Campo<TabPage>(form, "tabClientes");
      Application.DoEvents();
      Assert.False(salvar.Visible);
      Assert.Equal(Tema.Fundo, Campo<TabPage>(form, "tabJira").BackColor);   // a página recebe o fundo do tema em execução
    });
  }

  [Fact]
  public void Aba_Clientes_tem_filtro_arvore_e_botoes_na_ordem_original()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      Assert.Equal(new[] { "crtArvore", "flpAcoesCliente", "pnlTopo", "lblAvisoCatalogo" }, Filhos(form, "pnlClientes"));
      Assert.Equal(new Padding(8), Campo<Control>(form, "pnlClientes").Padding);
      Assert.Equal(new[] { "btnNovoCliente", "btnNovoProjeto", "btnRenomear", "btnChaveJira", "btnAlternarAtivo" }, Filhos(form, "flpAcoesCliente"));
      Assert.Equal(new[] { "Novo cliente", "Novo projeto", "Renomear", "Chave do Jira", "Desativar" },
        Campo<Control>(form, "flpAcoesCliente").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(DockStyle.Bottom, Campo<Control>(form, "flpAcoesCliente").Dock);
      Assert.Equal(new Padding(0, 10, 0, 0), Campo<Control>(form, "flpAcoesCliente").Padding);
      Assert.Equal(new[] { "txtFiltroCliente", "chkMostrarInativos" }, Filhos(form, "pnlTopo"));
      Assert.Equal(DockStyle.Top, Campo<Control>(form, "pnlTopo").Dock);
      Assert.Equal("Filtrar por cliente", Campo<TextBox>(form, "txtFiltroCliente").PlaceholderText);
      Assert.Equal("Mostrar inativos", Campo<Control>(form, "chkMostrarInativos").Text);
      var arvore = Campo<TreeView>(form, "arvore");
      Assert.Equal(BorderStyle.None, arvore.BorderStyle);
      Assert.False(arvore.HideSelection);
      Assert.Equal(26, arvore.ItemHeight);
      Assert.False(arvore.ShowLines);
      Assert.Equal(DockStyle.Fill, arvore.Dock);
      Assert.Equal(DockStyle.Top, Campo<Control>(form, "lblAvisoCatalogo").Dock);
      Assert.Equal(new Size(700, 0), Campo<Control>(form, "lblAvisoCatalogo").MaximumSize);
      Assert.Equal(Tema.Alerta, Campo<Control>(form, "lblAvisoCatalogo").ForeColor);
    });
  }

  [Fact]
  public void Sem_clientes_so_o_novo_cliente_fica_habilitado()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      Assert.True(Campo<Control>(form, "btnNovoCliente").Enabled);
      foreach (var n in new[] { "btnNovoProjeto", "btnRenomear", "btnChaveJira", "btnAlternarAtivo" })
        Assert.False(Campo<Control>(form, n).Enabled, n);
      Assert.Empty(Campo<TreeView>(form, "arvore").Nodes);
    });
  }

  [Fact]
  public void Aba_Jira_tem_a_grade_de_campos_e_o_teste_de_conexao()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      Assert.Equal(new[] { "flpTeste", "tblJira", "lblAvisoJira" }, Filhos(form, "pnlJira"));
      var grade = Campo<TableLayoutPanel>(form, "tblJira");
      Assert.Equal(2, grade.ColumnCount);
      Assert.Equal(5, grade.RowCount);
      Assert.Equal(new[] { 38f, 38f, 100f, 38f, 38f }, grade.RowStyles.Cast<RowStyle>().Select(r => r.Height));
      Assert.Equal(new[] { "URL", "Token", "Headers extras", "Timeout (s)", "" },
        Enumerable.Range(0, 5).Select(l => grade.GetControlFromPosition(0, l)!.Text));
      Assert.Equal(new[] { "txtUrl", "txtToken", "txtHeaders", "numTimeout", "chkVerificarSsl" },
        Enumerable.Range(0, 5).Select(l => grade.GetControlFromPosition(1, l)!.Name));
      Assert.Equal("ex.: https://jiraproducao.totvs.com.br", Campo<TextBox>(form, "txtUrl").PlaceholderText);
      Assert.True(Campo<TextBox>(form, "txtToken").UseSystemPasswordChar);
      var headers = Campo<TextBox>(form, "txtHeaders");
      Assert.True(headers.Multiline);
      Assert.True(headers.AcceptsReturn);
      Assert.False(headers.WordWrap);
      Assert.Equal(ScrollBars.Horizontal, headers.ScrollBars);
      var timeout = Campo<NumericUpDown>(form, "numTimeout");
      Assert.Equal(5, timeout.Minimum);
      Assert.Equal(300, timeout.Maximum);
      Assert.Equal(BorderStyle.FixedSingle, timeout.BorderStyle);   // o Tema.EstilizarCampo continua sendo aplicado em código
      Assert.Equal("Verificar certificado SSL", Campo<Control>(form, "chkVerificarSsl").Text);
      Assert.Equal(new[] { "btnTestar", "lblResultadoTeste" }, Filhos(form, "flpTeste"));
      Assert.Equal("Testar conexão", Campo<Control>(form, "btnTestar").Text);
      Assert.Equal(new Padding(0, 0, 12, 8), Campo<Control>(form, "btnTestar").Margin);
      Assert.Equal(new Size(560, 0), Campo<Control>(form, "lblResultadoTeste").MaximumSize);
      Assert.Equal(new Size(600, 0), Campo<Control>(form, "lblAvisoJira").MaximumSize);
      Assert.Equal(new Padding(8), Campo<Control>(form, "lblAvisoJira").Padding);
    });
  }

  [Fact]
  public void Sem_jira_configurado_mostra_o_aviso_e_o_timeout_padrao()
  {
    Sta.Executar(() =>
    {
      using var form = new ConfiguracoesGeraisForm();
      Assert.Equal("Jira desligado: informe a URL e o token.", Campo<Control>(form, "lblAvisoJira").Text);
      Assert.Equal("", Campo<TextBox>(form, "txtUrl").Text);
      Assert.Equal("", Campo<TextBox>(form, "txtToken").Text);
      Assert.True(Campo<CheckBox>(form, "chkVerificarSsl").Checked);
      Assert.InRange(Campo<NumericUpDown>(form, "numTimeout").Value, 5, 300);
    });
  }

  [Fact]
  public void Recarregar_continua_usando_BeginInvoke_com_lambda()
  {
    // o grupo de métodos viraria um delegate de 2 parâmetros opcionais e quebraria o BeginInvoke sem argumentos (bug já ocorrido)
    var fonte = File.ReadAllText(Path.Combine(RaizDoShell(), "ConfiguracoesGeraisForm.cs"));
    Assert.Contains("BeginInvoke(() => Recarregar())", fonte);
  }

  private static string RaizDoShell()
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AppsCm.Shell", "ConfiguracoesGeraisForm.cs"))) dir = dir.Parent;
    Assert.NotNull(dir);
    return Path.Combine(dir.FullName, "AppsCm.Shell");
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
