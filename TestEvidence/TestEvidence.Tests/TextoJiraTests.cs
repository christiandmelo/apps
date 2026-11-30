using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

public class TextoJiraTests
{
  [Fact]
  public void Html_QuebrasEListasEEntidades()
  {
    var html = "<p>Abrir&nbsp;a tela &amp; logar</p><p>Segundo<br/>parágrafo</p><ul><li>Um</li><li>Dois</li></ul>";
    Assert.Equal("Abrir a tela & logar\nSegundo\nparágrafo\n- Um\n- Dois", TextoJira.HtmlParaTexto(html));
  }

  [Fact]
  public void Html_RemoveTagsEColapsaLinhasVazias()
  {
    Assert.Equal("negrito\nfim", TextoJira.HtmlParaTexto("<p><strong>negrito</strong></p>\n\n<p></p><p>fim</p>"));
  }

  [Fact]
  public void Html_EntidadeEscapadaNaoViraTag()
  {
    Assert.Equal("<b> literal", TextoJira.HtmlParaTexto("&lt;b&gt; literal"));
  }

  [Theory]
  [InlineData(null)]
  [InlineData("")]
  public void Html_VazioOuNulo(string? entrada) => Assert.Equal("", TextoJira.HtmlParaTexto(entrada));

  [Fact]
  public void Wiki_TitulosNegritoItalicoELinks()
  {
    var wiki = "h2. Requisito\r\nO sistema *calcula* o desconto _vigente_ em [docs|https://x.invalid/d] e [https://y.invalid].";
    Assert.Equal("Requisito\nO sistema calcula o desconto vigente em docs e https://y.invalid.", TextoJira.WikiParaTexto(wiki));
  }

  [Fact]
  public void Wiki_ListasCodigoEImagem()
  {
    var wiki = "* item um\n** subitem\n{code:java}x{code}\n!tela.png|thumbnail!\nusa {{variavel}}";
    Assert.Equal("- item um\n- subitem\nx\nusa variavel", TextoJira.WikiParaTexto(wiki));
  }

  [Fact]
  public void Wiki_Tabelas()
  {
    var wiki = "||Faixa||Desconto||\n|0-100|0%|\n|acima|10%|";
    Assert.Equal("Faixa | Desconto\n0-100 | 0%\nacima | 10%", TextoJira.WikiParaTexto(wiki));
  }

  [Fact]
  public void Wiki_NaoQuebraSnakeCaseNemMultiplicacao()
  {
    Assert.Equal("campo nome_do_campo e 2 * 3", TextoJira.WikiParaTexto("campo nome_do_campo e 2 * 3"));
  }

  [Fact]
  public void Wiki_VazioOuNulo()
  {
    Assert.Equal("", TextoJira.WikiParaTexto(null));
    Assert.Equal("", TextoJira.WikiParaTexto(""));
  }
}
