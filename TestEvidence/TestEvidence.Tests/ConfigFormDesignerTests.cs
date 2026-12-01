using System.Reflection;
using System.Text.RegularExpressions;
using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o ConfigForm (partial class + .Designer.cs) monta todos os controles esperados e que o
/// InitializeComponent segue o estilo que o Designer do Visual Studio entende. Usa pasta temporária, nunca os dados reais.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class ConfigFormDesignerTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(PastaCompartilhada.VariavelPasta);

  public ConfigFormDesignerTests()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _pasta);
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  // nome do campo e tipo esperado, na ordem de TabIndex dentro da tabela de campos
  private static readonly (string Nome, Type Tipo)[] CamposDaTabela =
  {
    ("rotAtalhoEvidenciar", typeof(Rotulo)), ("txtAtalhoEvidenciar", typeof(CampoTexto)), ("btnTestarAtalhos", typeof(BotaoSecundario)),
    ("rotAtalhoRepetir", typeof(Rotulo)), ("txtAtalhoRepetir", typeof(CampoTexto)),
    ("rotPasta", typeof(Rotulo)), ("txtPasta", typeof(CampoTexto)), ("btnProcurarPasta", typeof(BotaoSecundario)),
    ("rotEtapas", typeof(Rotulo)), ("txtEtapas", typeof(CampoTexto)),
    ("chkLegenda", typeof(CheckBox)), ("chkMinimizar", typeof(CheckBox)),
    ("rotJira", typeof(Rotulo)), ("lblJira", typeof(Label)),
    ("lblTesteJira", typeof(Label)), ("btnTestarJira", typeof(BotaoSecundario)),
    ("chkPassos", typeof(CheckBox)),
    ("rotTipoDefeito", typeof(Rotulo)), ("cboTipoDefeito", typeof(CampoCombo)), ("btnBuscarTipos", typeof(BotaoSecundario)),
    ("rotLabelsDefeito", typeof(Rotulo)), ("txtLabelsDefeito", typeof(CampoTexto)),
    ("chkDocxDefeito", typeof(CheckBox)),
    ("rotCamposSalvos", typeof(Rotulo)), ("lblCamposSalvos", typeof(Label)), ("btnEsquecer", typeof(BotaoSecundario)),
  };

  private static object? Campo(Form form, string nome) =>
    typeof(ConfigForm).GetField(nome, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(form);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = new ConfigForm(new ConfiguracaoApp());
    var todos = CamposDaTabela.Concat(new[]
    {
      ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("tblCampos", typeof(TableLayoutPanel)),
      ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
      ("btnSalvar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
    });
    foreach (var (nome, tipo) in todos)
    {
      var controle = Campo(form, nome);
      Assert.True(controle is not null, $"campo {nome} não foi criado");
      Assert.IsType(tipo, controle);
      Assert.Equal(nome, ((Control)controle).Name);   // o Designer usa o campo e a propriedade Name iguais
    }
  }

  [Fact]
  public void Tabela_tem_a_ordem_de_tab_e_as_celulas_do_layout_original()
  {
    using var form = new ConfigForm(new ConfiguracaoApp());
    var tabela = (TableLayoutPanel)Campo(form, "tblCampos")!;
    Assert.Equal(3, tabela.ColumnCount);
    Assert.Equal(13, tabela.RowCount);
    Assert.Equal(new[] { 190F, 100F, 190F }, tabela.ColumnStyles.Cast<ColumnStyle>().Select(c => c.Width));
    Assert.Equal(new[] { SizeType.Absolute, SizeType.Percent, SizeType.Absolute }, tabela.ColumnStyles.Cast<ColumnStyle>().Select(c => c.SizeType));
    Assert.Equal(new[] { 36F, 36F, 36F, 88F, 36F, 36F, 36F, 36F, 36F, 36F, 36F, 36F, 36F }, tabela.RowStyles.Cast<RowStyle>().Select(r => r.Height));
    Assert.All(tabela.RowStyles.Cast<RowStyle>(), r => Assert.Equal(SizeType.Absolute, r.SizeType));

    // ordem de tab = ordem do layout original (rótulo, campo, botão, linha a linha)
    var porTab = tabela.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name);
    Assert.Equal(CamposDaTabela.Select(c => c.Nome), porTab);

    // as caixas e o rótulo do Jira usam também a 3ª coluna
    foreach (var nome in new[] { "chkLegenda", "chkMinimizar", "chkPassos", "chkDocxDefeito", "lblJira" })
      Assert.Equal(2, tabela.GetColumnSpan((Control)Campo(form, nome)!));
    Assert.Equal(1, tabela.GetColumnSpan((Control)Campo(form, "lblTesteJira")!));
    Assert.Equal(1, tabela.GetColumnSpan((Control)Campo(form, "lblCamposSalvos")!));
  }

  [Fact]
  public void Botoes_e_dialogo_mantem_o_comportamento_original()
  {
    using var form = new ConfigForm(new ConfiguracaoApp());
    Assert.Equal("Configurações", form.Text);
    Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
    Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
    Assert.False(form.MaximizeBox);
    Assert.False(form.MinimizeBox);
    Assert.False(form.ShowInTaskbar);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Null(form.AcceptButton);   // campo de etapas é multilinha
    Assert.Same(Campo(form, "btnCancelar"), form.CancelButton);
    Assert.Equal(DialogResult.Cancel, ((Button)Campo(form, "btnCancelar")!).DialogResult);
    Assert.True(((FaixaComBorda)Campo(form, "pnlRodape")!).BordaEmCima);
    var botoes = (FlowLayoutPanel)Campo(form, "flpBotoes")!;
    Assert.Equal(new[] { "btnSalvar", "btnCancelar" }, botoes.Controls.Cast<Control>().Select(c => c.Name));
    Assert.Equal(FlowDirection.RightToLeft, botoes.FlowDirection);
    Assert.Equal(Padding.Empty, ((Control)Campo(form, "btnSalvar")!).Margin);
    Assert.Equal(new Padding(20, 16, 20, 16), ((Control)Campo(form, "pnlCorpo")!).Padding);
    var etapas = (TextBox)Campo(form, "txtEtapas")!;
    Assert.True(etapas.Multiline);
    Assert.True(etapas.AcceptsReturn);
    // com o Jira não configurado (pasta temporária vazia), os botões de Jira começam desabilitados
    Assert.False(((Button)Campo(form, "btnTestarJira")!).Enabled);
    Assert.False(((Button)Campo(form, "btnBuscarTipos")!).Enabled);
    Assert.False(((Button)Campo(form, "btnEsquecer")!).Enabled);
  }

  [Fact]
  public void Carrega_os_valores_da_configuracao()
  {
    var config = new ConfiguracaoApp { AtalhoEvidenciar = "Ctrl+Alt+Q", PedirLegendaAposCaptura = false, MinimizarShellAoIniciar = true };
    using var form = new ConfigForm(config);
    Assert.Equal("Ctrl+Alt+Q", ((TextBox)Campo(form, "txtAtalhoEvidenciar")!).Text);
    Assert.False(((CheckBox)Campo(form, "chkLegenda")!).Checked);
    Assert.True(((CheckBox)Campo(form, "chkMinimizar")!).Checked);
    Assert.Equal(string.Join(Environment.NewLine, config.EtapasPadrao), ((TextBox)Campo(form, "txtEtapas")!).Text);
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  private static string Designer()
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "TestEvidence.UI", "ConfigForm.Designer.cs"))) dir = dir.Parent;
    Assert.NotNull(dir);
    return File.ReadAllText(Path.Combine(dir.FullName, "TestEvidence.UI", "ConfigForm.Designer.cs"));
  }

  private static string CorpoDoInitializeComponent()
  {
    var texto = Designer();
    var ini = texto.IndexOf("private void InitializeComponent()", StringComparison.Ordinal);
    var fim = texto.IndexOf("#endregion", ini, StringComparison.Ordinal);
    return texto[ini..fim];
  }

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_chamada_a_metodo_proprio()
  {
    var corpo = CorpoDoInitializeComponent();
    Assert.DoesNotContain("=>", corpo);
    Assert.DoesNotMatch(new Regex(@"\b(for|foreach|while|if|switch|var|using)\b\s*[\(\w]"), corpo);
    Assert.DoesNotContain("Tema.", corpo);   // o tema vem dos controles, nunca de chamadas no Designer
    Assert.DoesNotContain("delegate", corpo);
  }

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer()
  {
    var corpo = CorpoDoInitializeComponent();
    var linhas = corpo.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("//") && l != "{" && l != "}").Skip(1);
    var permitidas = new[]
    {
      @"^this\.\w+ = new [\w\.]+\(\);$",
      @"^this\.\w+\.(SuspendLayout|PerformLayout)\(\);$|^this\.\w+\.ResumeLayout\(false\);$|^this\.(SuspendLayout\(\)|ResumeLayout\(false\));$",
      @"^this\.(\w+\.)?\w+ = [^;]+;$",
      @"^this\.\w+\.Controls\.Add\(this\.\w+(, \d+, \d+)?\);$|^this\.Controls\.Add\(this\.\w+\);$",
      @"^this\.\w+\.(ColumnStyles|RowStyles)\.Add\(new System\.Windows\.Forms\.(Column|Row)Style\([\w\.]+, \d+F\)\);$",
      @"^this\.\w+\.SetColumnSpan\(this\.\w+, \d+\);$",
      @"^this\.(\w+\.)?(Click|FormClosed) \+= new System\.(Windows\.Forms\.FormClosedEventHandler|EventHandler)\(this\.\w+\);$",
    };
    foreach (var linha in linhas)
      Assert.True(permitidas.Any(p => Regex.IsMatch(linha, p)), $"construção fora do padrão do Designer: {linha}");
  }

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components()
  {
    var texto = Designer();
    Assert.Contains("private System.ComponentModel.IContainer components = null;", texto);
    Assert.Contains("protected override void Dispose(bool disposing)", texto);
    Assert.Contains("components.Dispose();", texto);
    var fimDoMetodo = texto.IndexOf("#endregion", StringComparison.Ordinal);
    var campos = texto[fimDoMetodo..];
    foreach (var (nome, _) in CamposDaTabela) Assert.Contains($" {nome};", campos);
  }
}
