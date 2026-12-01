using System.Text.Json;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Parse das respostas reais de createmeta (CESBHPLATSEGE, tipo Defeito (Sub-tarefa) id 10027).</summary>
public class CreateMetaTests
{
  internal static JsonElement Fixture(string arquivo)
  {
    var caminho = Path.Combine(AppContext.BaseDirectory, "exemplos-jira", arquivo);
    using var doc = JsonDocument.Parse(File.ReadAllText(caminho));
    return doc.RootElement.Clone();
  }

  internal static IReadOnlyList<CampoMeta> CamposDoDefeito() =>
    ParserCreateMeta.Campos(Fixture("real-createmeta-CESBHPLATSEGE-10027-defeito.json"));

  internal static CampoMeta Campo(string id) => CamposDoDefeito().Single(c => c.Id == id);

  [Fact]
  public void Campos_LeOs28CamposDaFixtureReal()
  {
    var campos = CamposDoDefeito();

    Assert.Equal(28, campos.Count);
    Assert.Equal(28, campos.Select(c => c.Id).Distinct().Count());
    Assert.Contains(campos, c => c.Id == "customfield_10030" && c.Nome == "Identificador");
  }

  [Fact]
  public void Campos_ObrigatoriosSaoOsOitoEsperados()
  {
    var obrigatorios = CamposDoDefeito().Where(c => c.Obrigatorio).Select(c => c.Id).OrderBy(x => x).ToList();

    Assert.Equal(
      new[] { "customfield_10026", "customfield_10030", "customfield_10092", "customfield_10094", "issuetype", "parent", "project", "summary" },
      obrigatorios);
  }

  [Fact]
  public void Campos_LeTipoDoSchema()
  {
    Assert.Equal("option", Campo("customfield_10030").Tipo);
    Assert.Contains("select", Campo("customfield_10030").Custom);
    Assert.Equal("option-with-child", Campo("customfield_10092").Tipo);
    Assert.Contains("cascadingselect", Campo("customfield_10092").Custom);
    Assert.Equal("array", Campo("components").Tipo);
    Assert.Equal("component", Campo("components").ItemTipo);
    Assert.Equal("priority", Campo("priority").Tipo);
    Assert.Equal("user", Campo("assignee").Tipo);
    Assert.Equal("datetime", Campo("customfield_10086").Tipo);
    Assert.True(Campo("customfield_13301").MultiLinha);   // textarea
    Assert.False(Campo("customfield_10127").MultiLinha);  // textfield
  }

  [Fact]
  public void Cascata_TemFilhosEIgnoraOpcoesDesabilitadas()
  {
    var tipoDefeito = Campo("customfield_10092");

    // do JSON: 13 pais, 6 habilitados com filhos e Planejamento + 5 antigos desabilitados
    Assert.DoesNotContain(tipoDefeito.ValoresPermitidos, o => o.Id == "11320");
    Assert.DoesNotContain(tipoDefeito.ValoresPermitidos, o => o.Id == "12108");
    Assert.Equal(7, tipoDefeito.ValoresPermitidos.Count);

    var funcionalidade = tipoDefeito.ValoresPermitidos.Single(o => o.Id == "11311");
    Assert.Equal("Funcionalidade", funcionalidade.Texto);
    Assert.Equal(5, funcionalidade.Filhos.Count);
    Assert.Equal("Defeito de regra de negócio", funcionalidade.Filhos.Single(f => f.Id == "11313").Texto);

    // Codificação tem 7 filhos no Jira, 2 desabilitados ("Objeto sem lock no TFS" e "Treinamento")
    var codificacao = tipoDefeito.ValoresPermitidos.Single(o => o.Id == "11316");
    Assert.Equal(5, codificacao.Filhos.Count);
    Assert.DoesNotContain(codificacao.Filhos, f => f.Id is "11318" or "79005");
  }

  [Fact]
  public void Select_IgnoraOpcoesDesabilitadas()
  {
    var identificador = Campo("customfield_10030");

    // 9 no Jira; só 4 habilitadas (Teste de Unidade, Documentação, Teste Integrado, Teste Sistêmico)
    Assert.Equal(new[] { "10270", "10271", "10273", "11409" }, identificador.ValoresPermitidos.Select(o => o.Id).ToArray());
    Assert.DoesNotContain(identificador.ValoresPermitidos, o => o.Texto == ".. SELECIONE ..");
    Assert.All(identificador.ValoresPermitidos, o => Assert.Empty(o.Filhos));
  }

  [Fact]
  public void ValorPadrao_VemDoDefaultValue()
  {
    Assert.Equal("10621", Campo("customfield_10026").Padrao?.Id);      // Originador: Codificação
    Assert.Equal("Codificação", Campo("customfield_10026").Padrao?.Texto);
    Assert.Equal("11261", Campo("customfield_10094").Padrao?.Id);      // Tipo de Teste: Manual
    Assert.Equal("Manual", Campo("customfield_10094").Padrao?.Texto);
    Assert.Null(Campo("customfield_10030").Padrao);                    // Identificador: sem default
    Assert.Null(Campo("customfield_10092").Padrao);                    // Tipo do Defeito: sem default
  }

  [Fact]
  public void Tipos_AchaODefeitoPeloNomeEMarcaSubtarefas()
  {
    var tipos = ParserCreateMeta.Tipos(Fixture("real-createmeta-CESBHPLATSEGE-issuetypes.json"));

    var defeito = ParserCreateMeta.Achar(tipos, "defeito (sub-tarefa)");
    Assert.NotNull(defeito);
    Assert.Equal("10027", defeito!.Id);
    Assert.True(defeito.Subtarefa);
    Assert.Contains(tipos, t => t.Nome == "Épico" && !t.Subtarefa);
    Assert.True(tipos.Count(t => t.Subtarefa) > 10);
    Assert.Null(ParserCreateMeta.Achar(tipos, "Tipo que não existe"));
  }

  [Fact]
  public void CamposLegado_LeOFormatoAntigoDoCreatemeta()
  {
    using var doc = JsonDocument.Parse("""
      {"projects":[{"key":"ABC","issuetypes":[
        {"id":"7","name":"Defeito (Sub-tarefa)","subtask":true,"fields":{
          "summary":{"required":true,"name":"Resumo","schema":{"type":"string"}},
          "customfield_10030":{"required":true,"name":"Identificador","schema":{"type":"option","custom":"x:select"},
            "allowedValues":[{"id":"1","value":"A"},{"id":"2","value":"B","disabled":true}]}}}]}]}
      """);

    var campos = ParserCreateMeta.CamposLegado(doc.RootElement, "defeito (sub-tarefa)");

    Assert.Equal(2, campos.Count);
    var identificador = campos.Single(c => c.Id == "customfield_10030");
    Assert.True(identificador.Obrigatorio);
    Assert.Equal(new[] { "1" }, identificador.ValoresPermitidos.Select(o => o.Id).ToArray());
    Assert.Single(ParserCreateMeta.TiposLegado(doc.RootElement));
    Assert.Empty(ParserCreateMeta.CamposLegado(doc.RootElement, "Outro"));
  }
}
