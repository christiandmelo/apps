using System.Reflection;
using System.Text.RegularExpressions;
using Xunit;

namespace AppsCm.Shell.Tests;

/// <summary>Verificações comuns dos testes de tela com .Designer.cs: o InitializeComponent só pode ter o que o serializador
/// do Visual Studio entende (sem lambda, laço, tema ou chamada a método próprio) e os campos ficam declarados no fim.</summary>
internal static class DesignerEstilo
{
  // as telas do shell ficam em AppsCm.Shell; o cadastro de clientes (controle e janela) em AppsCm.Compartilhado.UI
  private static readonly string[] Projetos = { "AppsCm.Shell", "AppsCm.Compartilhado.UI" };

  public static string Designer(string form)
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !Projetos.Any(p => File.Exists(Path.Combine(dir.FullName, p, form + ".Designer.cs")))) dir = dir.Parent;
    Assert.NotNull(dir);
    var projeto = Projetos.First(p => File.Exists(Path.Combine(dir.FullName, p, form + ".Designer.cs")));
    return File.ReadAllText(Path.Combine(dir.FullName, projeto, form + ".Designer.cs"));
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

  private static readonly string[] Permitidas =
  {
    @"^this\.\w+ = new [\w\.]+\(\);$",
    @"^this\.\w+ = new [\w\.]+\(this\.components\);$",
    @"^this\.\w+\.Items\.AddRange\(new System\.Windows\.Forms\.ToolStripItem\[\] \{ (this\.\w+(, )?)+ \}\);$",
    @"^this\.\w+\.(SuspendLayout|PerformLayout)\(\);$|^this\.\w+\.ResumeLayout\(false\);$|^this\.(SuspendLayout\(\)|PerformLayout\(\)|ResumeLayout\(false\));$",
    @"^\(\(System\.ComponentModel\.ISupportInitialize\)\(this\.\w+\)\)\.(BeginInit|EndInit)\(\);$",
    @"^this\.(\w+\.)?\w+ = [^;]+;$",
    @"^this\.\w+\.Controls\.Add\(this\.\w+(, \d+, \d+)?\);$|^this\.Controls\.Add\(this\.\w+\);$",
    @"^this\.\w+\.(ColumnStyles|RowStyles)\.Add\(new System\.Windows\.Forms\.(Column|Row)Style\([\w\.]+(, \d+F)?\)\);$",
    @"^this\.\w+\.SetColumnSpan\(this\.\w+, \d+\);$",
    @"^this\.\w+\.Columns\.AddRange\(new System\.Windows\.Forms\.ColumnHeader\[\] \{ (this\.\w+(, )?)+ \}\);$",
    @"^this\.(\w+\.)?\w+ \+= new System\.(Windows\.Forms\.)?\w+\(this\.\w+\);$",
  };

  public static void SoComandosConhecidos(string form)
  {
    var corpo = CorpoDoInitializeComponent(form);
    var linhas = corpo.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("//") && l != "{" && l != "}").Skip(1);
    foreach (var linha in linhas)
      Assert.True(Permitidas.Any(p => Regex.IsMatch(linha, p)), $"construção fora do padrão do Designer: {linha}");
  }

  public static void DeclaraCamposNoFimEDispose(string form, IEnumerable<string> campos)
  {
    var texto = Designer(form);
    Assert.Contains("private System.ComponentModel.IContainer components = null;", texto);
    Assert.Contains("protected override void Dispose(bool disposing)", texto);
    Assert.Contains("components.Dispose();", texto);
    Assert.Contains("AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F)", texto);
    Assert.Contains("AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi", texto);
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
