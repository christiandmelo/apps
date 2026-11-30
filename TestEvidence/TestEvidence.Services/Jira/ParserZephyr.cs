using System.Text.Json;
using System.Text.RegularExpressions;
using TestEvidence.Models;

namespace TestEvidence.Services.Jira;

/// <summary>Converte o JSON do Zephyr Scale (atm 1.0) nos modelos do app. Funções puras: sem rede.</summary>
public static class ParserZephyr
{
  private static readonly Regex InicioBdd = new(
    @"^\s*(Given|When|Then|And|But|Dado|Quando|Então|Entao|E|Mas)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex CabecalhoBdd = new(
    @"^\s*(Feature|Scenario|Scenario Outline|Background|Funcionalidade|Cenário|Cenario|Contexto|@|#)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

  public static CasoTesteResumo Resumo(JsonElement caso) =>
    new(caso.Str("key"), caso.Str("name"), caso.Str("status"));

  public static CasoTeste Caso(JsonElement caso)
  {
    var links = new List<string>();
    foreach (var l in caso.Prop("issueLinks").Itens())
    {
      // atm 1.0 devolve chaves (strings); tolera objetos { "key": ... }
      var chave = l.ValueKind == JsonValueKind.Object ? l.Str("key") : JsonTolerante.TextoDe(l);
      if (chave.Length > 0) links.Add(chave);
    }

    var script = caso.Prop("testScript");
    return new CasoTeste(
      caso.Str("key"),
      caso.Str("name"),
      TextoJira.HtmlParaTexto(caso.Str("objective")),
      TextoJira.HtmlParaTexto(caso.Str("precondition")),
      caso.Str("status"),
      script is null ? new List<PassoCasoTeste>() : Passos(script.Value),
      links);
  }

  /// <summary>testScript: STEP_BY_STEP (steps[]), PLAIN_TEXT (text vira um passo) ou BDD (uma linha Given/When/Then por passo).</summary>
  public static IReadOnlyList<PassoCasoTeste> Passos(JsonElement testScript)
  {
    var tipo = testScript.Str("type").ToUpperInvariant();
    var passos = new List<PassoCasoTeste>();

    if (tipo == "PLAIN_TEXT")
    {
      var texto = TextoJira.HtmlParaTexto(testScript.Str("text"));
      if (texto.Length > 0) passos.Add(new PassoCasoTeste { Ordem = 1, Descricao = texto });
    }
    else if (tipo == "BDD")
    {
      passos.AddRange(PassosBdd(TextoJira.HtmlParaTexto(testScript.Str("text"))));
    }
    else
    {
      // STEP_BY_STEP, ou tipo ausente com steps presentes
      foreach (var s in testScript.Prop("steps").Itens())
      {
        var descricao = TextoJira.HtmlParaTexto(s.Str("description"));
        if (descricao.Length == 0 && s.Str("testCaseKey") is { Length: > 0 } chamado)
          descricao = $"Executar o caso {chamado}";   // passo que chama outro caso
        passos.Add(new PassoCasoTeste
        {
          Ordem = passos.Count + 1,
          Descricao = descricao,
          DadosTeste = TextoJira.HtmlParaTexto(s.Str("testData")),
          ResultadoEsperado = TextoJira.HtmlParaTexto(s.Str("expectedResult"))
        });
      }
    }
    return passos;
  }

  /// <summary>Cada linha iniciada por Given/When/Then (e equivalentes em português) vira um passo.</summary>
  public static IReadOnlyList<PassoCasoTeste> PassosBdd(string texto)
  {
    var passos = new List<PassoCasoTeste>();
    foreach (var bruta in texto.Replace("\r", "").Split('\n'))
    {
      var linha = bruta.Trim();
      if (linha.Length == 0) continue;
      if (InicioBdd.IsMatch(linha))
        passos.Add(new PassoCasoTeste { Ordem = passos.Count + 1, Descricao = linha });
      else if (passos.Count > 0 && !CabecalhoBdd.IsMatch(linha))
        passos[^1].Descricao += "\n" + linha;   // continuação do passo anterior
    }
    if (passos.Count == 0 && texto.Trim().Length > 0)
      passos.Add(new PassoCasoTeste { Ordem = 1, Descricao = texto.Trim() });
    return passos;
  }
}
