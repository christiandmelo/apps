using TestEvidence.Models;
using Xunit;

namespace TestEvidence.Tests;

public class PadroesTestEvidenceTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-padroes-" + Guid.NewGuid().ToString("N"));

  public PadroesTestEvidenceTests() => Directory.CreateDirectory(_pasta);

  public void Dispose()
  {
    try { Directory.Delete(_pasta, true); } catch (IOException) { }
  }

  [Fact]
  public void ArquivoDistribuido_EstaNaSaidaEComAsSugestoesDoProjeto()
  {
    // o arquivo vem do projeto Models para a saída de quem o referencia (é o que vai no publish/instalador)
    Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, PadroesTestEvidence.NomeArquivo)));
    var p = PadroesTestEvidence.Carregar(AppContext.BaseDirectory);
    Assert.Equal("Teste Sistêmico", p.Defeito.SugestoesCampos["Identificador"]);
    Assert.Equal("Funcionalidade > Defeito de regra de negócio", p.Defeito.SugestoesCampos["tipo do defeito"]);
  }

  [Fact]
  public void SemArquivo_UsaOsEmbutidos()
  {
    var p = PadroesTestEvidence.Carregar(_pasta);
    Assert.Equal("Teste Sistêmico", p.Defeito.SugestoesCampos["Identificador"]);
  }

  [Fact]
  public void ArquivoInvalido_UsaOsEmbutidosSemLancar()
  {
    File.WriteAllText(Path.Combine(_pasta, PadroesTestEvidence.NomeArquivo), "{ isto não é json");
    var p = PadroesTestEvidence.Carregar(_pasta);
    Assert.Equal("Teste Sistêmico", p.Defeito.SugestoesCampos["Identificador"]);
  }

  [Fact]
  public void ArquivoComComentarios_ValeOQueEstaNele()
  {
    File.WriteAllText(Path.Combine(_pasta, PadroesTestEvidence.NomeArquivo),
      "{ // comentário\n \"Defeito\": { \"SugestoesCampos\": { \"Identificador\": \"Teste Integrado\", } } }");
    var p = PadroesTestEvidence.Carregar(_pasta);
    Assert.Equal("Teste Integrado", p.Defeito.SugestoesCampos["Identificador"]);
    Assert.False(p.Defeito.SugestoesCampos.ContainsKey("Tipo do Defeito"));
  }

  [Fact]
  public void SugestaoDaQa_SobrepoeOPadraoSemApagarOsOutros()
  {
    var opcoes = new OpcoesJiraEvidencia();
    opcoes.SugestoesCamposDefeito["identificador"] = "Teste Integrado";
    opcoes.SugestoesCamposDefeito["Tipo do Defeito"] = "  ";   // vazio não apaga o padrão
    var efetivas = PadroesTestEvidence.Embutidos().SugestoesDefeito(opcoes);
    Assert.Equal("Teste Integrado", efetivas["Identificador"]);
    Assert.Equal("Funcionalidade > Defeito de regra de negócio", efetivas["Tipo do Defeito"]);
  }

  [Fact]
  public void ConfigNova_NaoTrazSugestoesProprias()
  {
    // as sugestões padrão não ficam congeladas no configs.json de cada QA
    Assert.Empty(new OpcoesJiraEvidencia().SugestoesCamposDefeito);
  }
}
