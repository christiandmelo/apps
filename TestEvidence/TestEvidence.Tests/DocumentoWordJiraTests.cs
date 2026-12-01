using System.Drawing;
using System.IO.Compression;
using AppsCm.Compartilhado;
using TestEvidence.Models;
using TestEvidence.Services;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Gera um .docx de uma sessão fictícia com passos do Jira e confere o XML. O catálogo aponta para uma pasta temporária.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class DocumentoWordJiraTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(PastaCompartilhada.VariavelPasta);

  public DocumentoWordJiraTests()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, Path.Combine(_pasta, "compartilhado"));
    Directory.CreateDirectory(Path.Combine(_pasta, "sessao", "img"));
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  private static SessaoEvidencia Sessao(bool comJira)
  {
    var s = new SessaoEvidencia
    {
      Tarefa = "DEMO-12", Titulo = "Titulo", Inicio = DateTime.Now,
      Etapas = new() { "Passo 1", "Passo 2", "Resultado" }, EtapaAtual = "Passo 1"
    };
    if (!comJira) return s;
    s.JiraChave = "DEMO-12";
    s.JiraUrlIssue = "https://jira.exemplo.test/browse/DEMO-12";
    s.CasoTesteChave = "DEMO-T7";
    s.Passos = new()
    {
      new() { Ordem = 1, Descricao = "Abrir a tela de baixa", DadosTeste = "titulo 123", ResultadoEsperado = "Tela aberta" },
      new() { Ordem = 2, Descricao = "Confirmar a baixa", DadosTeste = "", ResultadoEsperado = "Juros calculados" }
    };
    return s;
  }

  private string Gerar(SessaoEvidencia s, out string rels)
  {
    var pasta = Path.Combine(_pasta, "sessao");
    using (var bmp = new Bitmap(40, 30)) bmp.Save(Path.Combine(pasta, "img", "a.png"), System.Drawing.Imaging.ImageFormat.Png);
    s.Evidencias.Add(new Evidencia { Etapa = "Passo 2", ArquivoImagem = Path.Combine("img", "a.png"), CapturadoEm = DateTime.Now, Legenda = "legenda" });
    var docx = Path.Combine(_pasta, "saida.docx");
    new DocumentoWordService().Gerar(s, pasta, docx);
    using var zip = ZipFile.OpenRead(docx);
    string Ler(string nome)
    {
      using var r = new StreamReader(zip.GetEntry(nome)!.Open());
      return r.ReadToEnd();
    }
    rels = Ler("word/_rels/document.xml.rels");
    return Ler("word/document.xml");
  }

  [Fact]
  public void ComJira_TemHyperlinkCasoTabelaDePassosEPrintsSobOPasso()
  {
    var xml = Gerar(Sessao(true), out var rels);

    Assert.Contains("<w:hyperlink", xml);
    Assert.Contains("https://jira.exemplo.test/browse/DEMO-12", rels);
    Assert.Contains("Caso de teste", xml);
    Assert.Contains("DEMO-T7", xml);
    Assert.Contains("Passos do caso de teste", xml);
    Assert.Contains("Resultado esperado", xml);
    Assert.Contains("Abrir a tela de baixa", xml);

    // a tabela de passos vem antes das evidências; a descrição do passo 2 fica entre o título da etapa e o print
    var tabela = xml.IndexOf("Passos do caso de teste", StringComparison.Ordinal);
    var titulo2 = xml.IndexOf("1. Passo 2", tabela, StringComparison.Ordinal);
    var descricao2 = xml.IndexOf("Confirmar a baixa", titulo2, StringComparison.Ordinal);
    var print = xml.IndexOf("<w:drawing", StringComparison.Ordinal);
    Assert.True(tabela < titulo2 && titulo2 < descricao2 && descricao2 < print);
  }

  [Fact]
  public void SemJira_NaoTemLinkNemTabelaDePassos()
  {
    var xml = Gerar(Sessao(false), out var rels);

    Assert.DoesNotContain("<w:hyperlink w:id", xml);
    Assert.DoesNotContain("Passos do caso de teste", xml);
    Assert.DoesNotContain("Caso de teste", xml);
    Assert.DoesNotContain("jira.exemplo.test", rels);
  }

  [Fact]
  public void ComDefeitos_TemSecaoFinalComAChaveComoHyperlink()
  {
    var s = Sessao(true);
    s.Defeitos.Add(new DefeitoRegistrado { Chave = "DEMO-900", Url = "https://jira.exemplo.test/browse/DEMO-900" });
    s.Defeitos.Add(new DefeitoRegistrado { Chave = "DEMO-901", Url = "https://jira.exemplo.test/browse/DEMO-901" });

    var xml = Gerar(s, out var rels);

    var titulo = xml.LastIndexOf("Defeitos registrados", StringComparison.Ordinal);   // a primeira ocorrência é a do índice
    Assert.True(titulo > xml.IndexOf("<w:drawing", StringComparison.Ordinal));   // depois das evidências
    Assert.True(xml.IndexOf("DEMO-900", titulo, StringComparison.Ordinal) > titulo);
    Assert.True(xml.IndexOf("DEMO-901", titulo, StringComparison.Ordinal) > titulo);
    Assert.Contains("https://jira.exemplo.test/browse/DEMO-900", rels);
    Assert.Contains("https://jira.exemplo.test/browse/DEMO-901", rels);
  }

  [Fact]
  public void SemDefeitos_NaoTemASecao()
  {
    var xml = Gerar(Sessao(true), out _);
    Assert.DoesNotContain("Defeitos registrados", xml);
  }
}
