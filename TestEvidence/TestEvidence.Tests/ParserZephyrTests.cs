using System.Text.Json;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

public class ParserZephyrTests
{
  private static JsonElement Fixture(string arquivo)
  {
    var caminho = Path.Combine(AppContext.BaseDirectory, "exemplos-jira", arquivo);
    using var doc = JsonDocument.Parse(File.ReadAllText(caminho));
    return doc.RootElement.Clone();
  }

  [Fact]
  public void StepByStep_ConverteHtmlDosPassos()
  {
    var casos = Fixture("search-testcases.json");
    var caso = ParserZephyr.Caso(casos[0]);

    Assert.Equal("DEMO-T1", caso.Chave);
    Assert.Equal("Validar o desconto de 10%.", caso.Objetivo);
    Assert.Equal("- Usuário logado\n- Produto cadastrado", caso.PreCondicao);
    Assert.Equal(2, caso.Passos.Count);

    Assert.Equal(1, caso.Passos[0].Ordem);
    Assert.Equal("Abrir a tela de pedido\nInformar o cliente & produto", caso.Passos[0].Descricao);
    Assert.Equal("Cliente: ACME\nValor: 150", caso.Passos[0].DadosTeste);
    Assert.Equal("Tela exibida sem erros", caso.Passos[0].ResultadoEsperado);

    Assert.Equal(2, caso.Passos[1].Ordem);
    Assert.Equal("- Clicar em Calcular\n- Conferir o total", caso.Passos[1].Descricao);
    Assert.Equal("", caso.Passos[1].DadosTeste);   // null no JSON
  }

  [Fact]
  public void PlainText_ViraUmPassoUnico()
  {
    var caso = ParserZephyr.Caso(Fixture("search-testcases.json")[1]);
    Assert.Equal("", caso.Objetivo);   // null no JSON
    var passo = Assert.Single(caso.Passos);
    Assert.Equal(1, passo.Ordem);
    Assert.Equal("Abrir o pedido.\nConferir que o desconto aparece.", passo.Descricao);
  }

  [Fact]
  public void Bdd_CadaLinhaGivenWhenThenViraPasso()
  {
    var caso = ParserZephyr.Caso(Fixture("search-testcases.json")[2]);
    Assert.Equal(4, caso.Passos.Count);
    Assert.Equal("Given um pedido de 150", caso.Passos[0].Descricao);
    Assert.Equal("And o cliente ACME", caso.Passos[1].Descricao);
    Assert.Equal("When calcular o total", caso.Passos[2].Descricao);
    Assert.Equal("Then o desconto e de 10%\nvisto na tela", caso.Passos[3].Descricao);   // continuação
    Assert.Equal(new[] { 1, 2, 3, 4 }, caso.Passos.Select(p => p.Ordem));
  }

  [Fact]
  public void Bdd_EmPortugues()
  {
    var passos = ParserZephyr.PassosBdd("Dado um pedido\nQuando calcular\nEntão aparece o desconto");
    Assert.Equal(3, passos.Count);
    Assert.Equal("Então aparece o desconto", passos[2].Descricao);
  }

  [Fact]
  public void Bdd_SemPalavrasChave_ViraUmPasso()
  {
    var passos = ParserZephyr.PassosBdd("texto livre");
    Assert.Equal("texto livre", Assert.Single(passos).Descricao);
  }

  [Fact]
  public void Caso_ComIssueLinks()
  {
    var caso = ParserZephyr.Caso(Fixture("testcase-step-by-step.json"));
    Assert.Equal(new[] { "DEMO-101" }, caso.IssueLinks);
    Assert.Equal("Approved", caso.Status);
  }

  [Fact]
  public void Caso_SemLinkNemCampos_NaoQuebra()
  {
    var caso = ParserZephyr.Caso(Fixture("testcase-sem-link.json"));
    Assert.Empty(caso.IssueLinks);
    Assert.Single(caso.Passos);

    using var vazio = JsonDocument.Parse("{}");
    var minimo = ParserZephyr.Caso(vazio.RootElement);
    Assert.Equal("", minimo.Chave);
    Assert.Empty(minimo.Passos);
  }

  [Fact]
  public void Resumo_LeChaveNomeEStatus()
  {
    var r = ParserZephyr.Resumo(Fixture("search-testcases.json")[0]);
    Assert.Equal(new CasoTesteResumo("DEMO-T1", "Aplicar desconto em pedido acima de 100", "Approved"), r);
  }

  [Fact]
  public void Issue_DescricaoWikiDaFixtureConverte()
  {
    var issue = Fixture("issue.json");
    var texto = TextoJira.WikiParaTexto(issue.GetProperty("fields").GetProperty("description").GetString());
    Assert.StartsWith("Requisito\nO sistema deve calcular o desconto conforme a regra vigente.", texto);
    Assert.Contains("- Ver documentação", texto);
    Assert.Contains("Faixa | Desconto", texto);
    Assert.DoesNotContain("tela.png", texto);
  }

  // ---------- respostas reais (etapa 0, CESBHPLATSEGE-658) ----------

  [Fact]
  public void Real_BuscaTrazOsSeisCasosComResumo()
  {
    var casos = Fixture("real-search-CESBHPLATSEGE-658.json").EnumerateArray().Select(ParserZephyr.Resumo).ToList();
    Assert.Equal(6, casos.Count);
    Assert.Equal("CESBHPLATSEGE-T77", casos[0].Chave);
    Assert.StartsWith("CT01", casos[0].Nome);
    Assert.All(casos, c => Assert.Equal("Approved", c.Status));
  }

  [Fact]
  public void Real_CasoStepByStepComLinkDaTarefa()
  {
    var caso = ParserZephyr.Caso(Fixture("real-testcase-CESBHPLATSEGE-T77.json"));
    Assert.Equal("CESBHPLATSEGE-T77", caso.Chave);
    Assert.Equal(new[] { "CESBHPLATSEGE-658" }, caso.IssueLinks);
    Assert.StartsWith("Garantir que", caso.Objetivo);
    Assert.Equal("", caso.PreCondicao);
    Assert.Equal(4, caso.Passos.Count);
    Assert.Equal(1, caso.Passos[0].Ordem);
    Assert.StartsWith("Acessar a tela", caso.Passos[0].Descricao);
    Assert.Equal("", caso.Passos[0].DadosTeste);   // testData não vem quando está vazio
    Assert.StartsWith("A tela é carregada", caso.Passos[0].ResultadoEsperado);
  }

  [Fact]
  public void Real_DescricaoDaIssueViraTexto()
  {
    var issue = Fixture("real-issue-CESBHPLATSEGE-658.json");
    var texto = TextoJira.WikiParaTexto(issue.GetProperty("fields").GetProperty("description").GetString());
    Assert.Contains("INFORMAÇÕES BÁSICAS", texto);
    Assert.Contains("Versão RM | 12.1.2602", texto);
    Assert.DoesNotContain("h3.", texto);
    Assert.DoesNotContain("||", texto);
    Assert.DoesNotContain("docs.google.com", texto);   // [texto|url] vira só o texto
  }

  [Theory]
  [InlineData("CESBHPLATSEGE-T45", true)]
  [InlineData("cesbh-t7", true)]
  [InlineData(" DEMO-T1 ", true)]
  [InlineData("DEMO_X1-T10", true)]
  [InlineData("DEMO-101", false)]
  [InlineData("DEMO-T", false)]
  [InlineData("T123", false)]
  [InlineData("", false)]
  [InlineData(null, false)]
  public void DeteccaoDeChaveDeCaso(string? chave, bool esperado) =>
    Assert.Equal(esperado, ImportadorTarefa.EhChaveDeCaso(chave));
}
