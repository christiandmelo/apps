using System.Text.Json.Nodes;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Valor digitado + CampoMeta → JSON do campo, uma linha da tabela de tipos por teste.</summary>
public class ConversorCampoTests
{
  private static CampoMeta Meta(string tipo, string itens = "", string custom = "") =>
    new("customfield_1", "Campo", true, tipo, itens, custom, Array.Empty<OpcaoCampo>(), null);

  private static readonly System.Text.Json.JsonSerializerOptions Opcoes = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

  private static string Json(JsonNode? n) => n?.ToJsonString(Opcoes) ?? "null";

  [Fact]
  public void String_VaiComoTexto()
  {
    Assert.Equal("\"texto livre\"", Json(ConversorCampo.Converter(Meta("string"), ValorCampo.DeTexto("texto livre"))));
    Assert.Null(ConversorCampo.Converter(Meta("string"), ValorCampo.DeTexto("   ")));
  }

  [Fact]
  public void StringDoCampoRealDeTextoLongo_VaiComoTexto()
  {
    var campo = CreateMetaTests.Campo("customfield_13301");   // Causa Ocorrência (textarea)
    Assert.Equal("\"linha 1\\nlinha 2\"", Json(ConversorCampo.Converter(campo, ValorCampo.DeTexto("linha 1\nlinha 2"))));
  }

  [Fact]
  public void Number_VaiComoNumero()
  {
    Assert.Equal("123", Json(ConversorCampo.Converter(Meta("number"), ValorCampo.DeTexto("123"))));
    Assert.Equal("12.5", Json(ConversorCampo.Converter(Meta("number"), ValorCampo.DeTexto("12.5"))));
    Assert.Equal("12.5", Json(ConversorCampo.Converter(Meta("number"), ValorCampo.DeTexto("12,5"))));
    Assert.Equal("1234.56", Json(ConversorCampo.Converter(Meta("number"), ValorCampo.DeTexto("1.234,56"))));
    Assert.Null(ConversorCampo.Converter(Meta("number"), ValorCampo.DeTexto("abc")));
  }

  [Fact]
  public void Date_VaiComoDataIso()
  {
    var data = new DateTimeOffset(2026, 11, 23, 15, 40, 0, TimeSpan.FromHours(-3));
    Assert.Equal("\"2026-11-23\"", Json(ConversorCampo.Converter(Meta("date"), ValorCampo.DeData(data))));
  }

  [Fact]
  public void DateTime_VaiComoIso8601ComOffset()
  {
    var data = new DateTimeOffset(2026, 11, 23, 15, 40, 5, TimeSpan.FromHours(-3));
    var campoReal = CreateMetaTests.Campo("customfield_10086");   // Data e Hora de Início
    Assert.Equal("\"2026-11-23T15:40:05.000-0300\"", Json(ConversorCampo.Converter(campoReal, ValorCampo.DeData(data))));

    var leste = new DateTimeOffset(2026, 1, 2, 3, 4, 5, new TimeSpan(5, 30, 0));
    Assert.Equal("\"2026-01-02T03:04:05.000+0530\"", Json(ConversorCampo.Converter(Meta("datetime"), ValorCampo.DeData(leste))));
  }

  [Fact]
  public void Option_VaiComoId_ComOCampoRealIdentificador()
  {
    var identificador = CreateMetaTests.Campo("customfield_10030");

    Assert.Equal("{\"id\":\"11409\"}", Json(ConversorCampo.Converter(identificador, ValorCampo.DeOpcao("11409"))));
    Assert.Null(ConversorCampo.Converter(identificador, ValorCampo.DeOpcao("")));
    Assert.Null(ConversorCampo.Converter(identificador, ValorCampo.DeOpcao(null)));
  }

  [Fact]
  public void Priority_VaiComoId_ComOCampoReal()
  {
    Assert.Equal("{\"id\":\"10001\"}", Json(ConversorCampo.Converter(CreateMetaTests.Campo("priority"), ValorCampo.DeOpcao("10001"))));
  }

  [Fact]
  public void ArrayDeComponent_VaiComoListaDeIds_ComOCampoReal()
  {
    var componentes = CreateMetaTests.Campo("components");

    Assert.Equal("[{\"id\":\"81785\"},{\"id\":\"81786\"}]", Json(ConversorCampo.Converter(componentes, ValorCampo.DeOpcoes(new[] { "81785", "81786" }))));
    Assert.Null(ConversorCampo.Converter(componentes, ValorCampo.DeOpcoes(Array.Empty<string>())));
  }

  [Fact]
  public void ArrayDeOption_ComOMultiselectReal()
  {
    var dimensao = CreateMetaTests.Campo("customfield_24601");
    Assert.Equal("array", dimensao.Tipo);
    Assert.Equal("option", dimensao.ItemTipo);
    Assert.Equal("[{\"id\":\"274339\"}]", Json(ConversorCampo.Converter(dimensao, ValorCampo.DeOpcoes(new[] { "274339" }))));
  }

  [Fact]
  public void User_VaiComoLogin_ComOCampoReal()
  {
    Assert.Equal("{\"name\":\"fulano.silva\"}", Json(ConversorCampo.Converter(CreateMetaTests.Campo("customfield_10089"), ValorCampo.DeTexto(" fulano.silva "))));
    Assert.Null(ConversorCampo.Converter(CreateMetaTests.Campo("assignee"), ValorCampo.DeTexto("")));
  }

  [Fact]
  public void Cascata_VaiComoPaiEFilho_ComOCampoRealTipoDoDefeito()
  {
    var tipoDefeito = CreateMetaTests.Campo("customfield_10092");

    Assert.Equal("{\"id\":\"11311\",\"child\":{\"id\":\"11313\"}}", Json(ConversorCampo.Converter(tipoDefeito, ValorCampo.DeCascata("11311", "11313"))));
    Assert.Equal("{\"id\":\"11311\"}", Json(ConversorCampo.Converter(tipoDefeito, ValorCampo.DeCascata("11311", null))));
    Assert.Null(ConversorCampo.Converter(tipoDefeito, ValorCampo.DeCascata(null, "11313")));
  }

  [Fact]
  public void Suporta_SoOsTiposDaTabela()
  {
    var campos = CreateMetaTests.CamposDoDefeito();

    Assert.True(ConversorCampo.Suporta(campos.Single(c => c.Id == "customfield_10030")));   // select
    Assert.True(ConversorCampo.Suporta(campos.Single(c => c.Id == "customfield_10092")));   // cascata
    Assert.True(ConversorCampo.Suporta(campos.Single(c => c.Id == "components")));          // array de component
    Assert.False(ConversorCampo.Suporta(campos.Single(c => c.Id == "attachment")));         // array de attachment
    Assert.False(ConversorCampo.Suporta(campos.Single(c => c.Id == "labels")));             // array de string
    Assert.False(ConversorCampo.Suporta(campos.Single(c => c.Id == "parent")));             // issuelink
    Assert.False(ConversorCampo.Suporta(Meta("project")));
    Assert.False(ConversorCampo.Suporta(Meta("")));
  }

  [Fact]
  public void CampoNaoSuportado_Lanca()
  {
    Assert.Throws<NotSupportedException>(() => ConversorCampo.Converter(Meta("issuelink"), ValorCampo.DeTexto("X-1")));
  }
}
