using System.Reflection;
using System.Text.RegularExpressions;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Verificações comuns dos testes de tela com .Designer.cs: o InitializeComponent só pode ter o que o serializador
/// do Visual Studio entende (sem lambda, laço, tema ou chamada a método próprio) e os campos ficam declarados no fim.</summary>
internal static class DesignerEstilo
{
  public static string Designer(string form)
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "TestEvidence.UI", form + ".Designer.cs"))) dir = dir.Parent;
    Assert.NotNull(dir);
    return File.ReadAllText(Path.Combine(dir.FullName, "TestEvidence.UI", form + ".Designer.cs"));
  }

  public static string CorpoDoInitializeComponent(string form)
  {
    var texto = Designer(form);
    var ini = texto.IndexOf("private void InitializeComponent()", StringComparison.Ordinal);
    var fim = texto.IndexOf("#endregion", ini, StringComparison.Ordinal);
    return texto[ini..fim];
  }

  public static void SemLambdaLacoOuTema(string form)
  {
    var corpo = CorpoDoInitializeComponent(form);
    Assert.DoesNotContain("=>", corpo);
    Assert.DoesNotMatch(new Regex(@"\b(for|foreach|while|if|switch|var|using)\b\s*[\(\w]"), corpo);
    Assert.DoesNotContain("Tema.", corpo);   // o tema vem dos controles, nunca de chamadas no Designer
    Assert.DoesNotContain("delegate", corpo);
  }

  // Aceita os dois estilos que o Designer grava: o antigo ("this.x = new System.Windows.Forms.Panel();")
  // e o do VS 2022 ("x = new Panel();"). As linhas são normalizadas sem "this." antes de comparar.
  private static readonly string[] Permitidas =
  {
    @"^\w+ = new [\w\.]+\(\);$",
    @"^\w+ = new [\w\.]+\(components\);$",
    @"^\w+\.Items\.AddRange\(new [\w\.]*ToolStripItem\[\] \{ (\w+(, )?)+ \}\);$",
    @"^\w+\.(SuspendLayout|PerformLayout)\(\);$|^\w+\.ResumeLayout\(false\);$|^(SuspendLayout\(\)|PerformLayout\(\)|ResumeLayout\(false\));$",
    @"^\(\([\w\.]*ISupportInitialize\)\(?\w+\)?\)\.(BeginInit|EndInit)\(\);$",
    @"^(\w+\.)?\w+ = [^;]+;$",
    @"^\w+\.Controls\.Add\(\w+(, \d+, \d+)?\);$|^Controls\.Add\(\w+\);$",
    @"^\w+\.(ColumnStyles|RowStyles)\.Add\(new [\w\.]*(Column|Row)Style\([\w\.]+(, \d+F)?\)\);$",
    @"^\w+\.SetColumnSpan\(\w+, \d+\);$",
    @"^\w+\.Columns\.AddRange\(new [\w\.]*ColumnHeader\[\] \{ (\w+(, )?)+ \}\);$",
    @"^(\w+\.)?\w+ \+= (new [\w\.]+\()?\w+\)?;$",
  };

  public static void SoComandosConhecidos(string form)
  {
    var corpo = CorpoDoInitializeComponent(form);
    var linhas = corpo.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("//") && l != "{" && l != "}").Skip(1);
    foreach (var linha in linhas)
    {
      var normalizada = linha.Replace("this.", "");
      Assert.True(Permitidas.Any(p => Regex.IsMatch(normalizada, p)), $"construção fora do padrão do Designer: {linha}");
    }
  }

  public static void DeclaraCamposNoFimEDispose(string form, IEnumerable<string> campos)
  {
    var texto = Designer(form);
    Assert.Contains("private System.ComponentModel.IContainer components = null;", texto);
    Assert.Contains("protected override void Dispose(bool disposing)", texto);
    Assert.Contains("components.Dispose();", texto);
    // base 96 DPI: o designer abre a 100% (ForceDesignerDPIUnaware); 144F aqui = salvo a 150%
    Assert.Matches(new Regex(@"AutoScaleDimensions = new ([\w\.]+\.)?SizeF\(96F, 96F\)"), texto);
    Assert.Matches(new Regex(@"AutoScaleMode = ([\w\.]+\.)?AutoScaleMode\.Dpi"), texto);
    var fimDoMetodo = texto.IndexOf("#endregion", StringComparison.Ordinal);
    var declarados = texto[fimDoMetodo..];
    foreach (var nome in campos) Assert.Contains($" {nome};", declarados);
  }

  public static object? Campo(object form, string nome) =>
    form.GetType().GetField(nome, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(form);

  /// <summary>Dispara o Click do controle sem precisar mostrar a tela (PerformClick exige janela criada).</summary>
  public static void Clicar(Control controle) =>
    typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(controle, new object[] { EventArgs.Empty });

  /// <summary>Cada campo existe, tem o tipo esperado e o Name igual ao do campo (o que o Designer grava).</summary>
  public static void Controles(object form, IEnumerable<(string Nome, Type Tipo)> esperados)
  {
    foreach (var (nome, tipo) in esperados)
    {
      var controle = Campo(form, nome);
      Assert.True(controle is not null, $"campo {nome} não foi criado");
      Assert.IsType(tipo, controle);
      Assert.Equal(nome, ((Control)controle).Name);
    }
  }
}

/// <summary>Aponta a pasta compartilhada (catálogo, conexão do Jira) para uma pasta temporária durante o teste: nunca usa os dados reais.</summary>
internal sealed class PastaCompartilhadaTemporaria : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta);

  public PastaCompartilhadaTemporaria()
  {
    Environment.SetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta, _pasta);
  }

  public string Pasta => _pasta;

  /// <summary>Grava uma conexão do Jira de mentira, só para o app considerar o Jira configurado.</summary>
  public static void ConfigurarJiraDeMentira()
  {
    var conexao = new AppsCm.Compartilhado.ConexaoJira { Url = "https://jira.exemplo.test" };
    conexao.DefinirToken("fake");
    conexao.Salvar();
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }
}

/// <summary>Os combos com preenchimento automático (AutoCompleteSource) exigem thread STA (OLE); o xUnit roda em MTA.</summary>
internal static class Sta
{
  public static void Executar(Action acao)
  {
    Exception? erro = null;
    var thread = new Thread(() =>
    {
      try { acao(); }
      catch (Exception ex) { erro = ex; }
    });
    thread.SetApartmentState(ApartmentState.STA);
    thread.Start();
    thread.Join();
    if (erro != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(erro).Throw();
  }
}

internal static class JanelaDeTeste
{
  /// <summary>Mostra a tela fora da área visível e processa a fila de mensagens: com a janela criada a visibilidade, a seleção e os eventos funcionam.</summary>
  public static T MostrarForaDaTela<T>(T form) where T : Form
  {
    form.StartPosition = FormStartPosition.Manual;
    form.Location = new Point(-10000, -10000);
    form.ShowInTaskbar = false;
    form.Show();
    Application.DoEvents();
    return form;
  }
}
