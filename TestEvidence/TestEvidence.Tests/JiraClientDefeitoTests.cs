using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>CriarIssue, Anexar, CreateMeta e leitura de erros do JiraClient, com um HttpMessageHandler falso (nenhuma chamada real).</summary>
public sealed class JiraClientDefeitoTests : IDisposable
{
  private const string Token = "token-super-secreto-123";

  private sealed record Chamada(HttpMethod Metodo, string Url, string Corpo, IReadOnlyDictionary<string, string> Headers, string TipoConteudo);

  private sealed class HandlerFalso : HttpMessageHandler
  {
    public List<Chamada> Chamadas { get; } = new();
    public Func<HttpRequestMessage, string, HttpResponseMessage> Responder { get; set; } = (_, _) => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
      var corpo = request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
      var headers = request.Headers.ToDictionary(h => h.Key, h => string.Join(",", h.Value), StringComparer.OrdinalIgnoreCase);
      Chamadas.Add(new Chamada(request.Method, request.RequestUri!.AbsoluteUri, corpo, headers, request.Content?.Headers.ContentType?.ToString() ?? ""));
      return Responder(request, corpo);
    }
  }

  private readonly HandlerFalso _handler = new();
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-cli-" + Guid.NewGuid().ToString("N"));

  public JiraClientDefeitoTests() => Directory.CreateDirectory(_pasta);

  public void Dispose()
  {
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  private JiraClient Cliente() => JiraClient.ParaTeste(new HttpClient(_handler), "https://jira.exemplo.test/", Token);

  private static HttpResponseMessage Json(HttpStatusCode status, string corpo) =>
    new(status) { Content = new StringContent(corpo, Encoding.UTF8, "application/json") };

  private static string Fixture(string nome) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "exemplos-jira", nome));

  [Fact]
  public async Task CriarIssue_PostaOsFieldsEmUmObjetoFieldsEDevolveChaveIdESelf()
  {
    _handler.Responder = (_, _) => Json(HttpStatusCode.Created, "{\"id\":\"9001\",\"key\":\"CESBHPLATSEGE-9001\",\"self\":\"https://jira.exemplo.test/rest/api/2/issue/9001\"}");
    var fields = new JsonObject { ["summary"] = "Defeito - ação", ["project"] = new JsonObject { ["key"] = "CESBHPLATSEGE" } };

    var r = await Cliente().CriarIssueAsync(fields);

    Assert.Equal(new IssueCriada("CESBHPLATSEGE-9001", "9001", "https://jira.exemplo.test/rest/api/2/issue/9001"), r);
    var chamada = Assert.Single(_handler.Chamadas);
    Assert.Equal(HttpMethod.Post, chamada.Metodo);
    Assert.Equal("https://jira.exemplo.test/rest/api/2/issue", chamada.Url);
    Assert.StartsWith("application/json", chamada.TipoConteudo);
    var corpo = JsonNode.Parse(chamada.Corpo)!;
    Assert.Equal("Defeito - ação", (string?)corpo["fields"]!["summary"]);
    Assert.Equal("CESBHPLATSEGE", (string?)corpo["fields"]!["project"]!["key"]);
  }

  [Fact]
  public async Task CriarIssue_400DoJira_TrazOsErrosPorCampo_EOTokenNaoVaza()
  {
    _handler.Responder = (_, _) => Json(HttpStatusCode.BadRequest,
      "{\"errorMessages\":[],\"errors\":{\"customfield_10030\":\"Identificador é obrigatório.\"},\"debug\":\"" + Token + "\"}");

    var ex = await Assert.ThrowsAsync<JiraException>(() => Cliente().CriarIssueAsync(new JsonObject()));

    Assert.Equal(TipoErroJira.Validacao, ex.Tipo);
    Assert.Equal(400, ex.Status);
    Assert.Equal("Identificador é obrigatório.", ex.Erros.Campos["customfield_10030"]);
    Assert.Contains("customfield_10030", ex.Mensagem);
    Assert.DoesNotContain(Token, ex.Mensagem);
    Assert.DoesNotContain(Token, ex.Detalhe);
    Assert.DoesNotContain(Token, ex.ToString());
  }

  [Fact]
  public async Task CriarIssue_SemChaveNaResposta_EhRespostaInvalida()
  {
    _handler.Responder = (_, _) => Json(HttpStatusCode.Created, "{}");
    var ex = await Assert.ThrowsAsync<JiraException>(() => Cliente().CriarIssueAsync(new JsonObject()));
    Assert.Equal(TipoErroJira.RespostaInvalida, ex.Tipo);
  }

  [Fact]
  public async Task Anexar_EnviaMultipartComCampoFileEHeaderNoCheck()
  {
    var arquivo = Path.Combine(_pasta, "001.png");
    File.WriteAllBytes(arquivo, new byte[] { 1, 2, 3, 4 });
    _handler.Responder = (_, _) => Json(HttpStatusCode.OK, "[{\"id\":\"1\",\"filename\":\"evidencia-001.png\"}]");

    await Cliente().AnexarAsync("cesbhplatsege-9001", arquivo, "evidencia-001.png");

    var chamada = Assert.Single(_handler.Chamadas);
    Assert.Equal(HttpMethod.Post, chamada.Metodo);
    Assert.Equal("https://jira.exemplo.test/rest/api/2/issue/CESBHPLATSEGE-9001/attachments", chamada.Url);
    Assert.Equal("no-check", chamada.Headers["X-Atlassian-Token"]);
    Assert.StartsWith("multipart/form-data", chamada.TipoConteudo);
    Assert.Contains("name=file", chamada.Corpo);
    Assert.Contains("filename=evidencia-001.png", chamada.Corpo);
    Assert.Contains("Content-Type: image/png", chamada.Corpo);
  }

  [Fact]
  public async Task Anexar_ArquivoInexistente_NaoChamaOJira()
  {
    await Assert.ThrowsAsync<FileNotFoundException>(() => Cliente().AnexarAsync("X-1", Path.Combine(_pasta, "nao-existe.png"), "a.png"));
    Assert.Empty(_handler.Chamadas);
  }

  [Fact]
  public async Task Anexar_403_ViraErroDeCredencialSemOToken()
  {
    var arquivo = Path.Combine(_pasta, "a.png");
    File.WriteAllBytes(arquivo, new byte[] { 1 });
    _handler.Responder = (_, _) => Json(HttpStatusCode.Forbidden, "{\"message\":\"XSRF check failed " + Token + "\"}");

    var ex = await Assert.ThrowsAsync<JiraException>(() => Cliente().AnexarAsync("X-1", arquivo, "a.png"));

    Assert.Equal(TipoErroJira.Credencial, ex.Tipo);
    Assert.DoesNotContain(Token, ex.Detalhe);
  }

  [Fact]
  public async Task CreateMeta_UsaARotaNovaPedindo200PorPaginaEAchaOTipoPeloNome()
  {
    _handler.Responder = (req, _) => req.RequestUri!.AbsolutePath.EndsWith("/issuetypes")
      ? Json(HttpStatusCode.OK, Fixture("real-createmeta-CESBHPLATSEGE-issuetypes.json").Replace("\"total\": 65", "\"total\": 50").Replace("\"isLast\": false", "\"isLast\": true"))
      : Json(HttpStatusCode.OK, Fixture("real-createmeta-CESBHPLATSEGE-10027-defeito.json"));

    var campos = await Cliente().CreateMetaAsync("cesbhplatsege", "Defeito (Sub-tarefa)");

    Assert.Equal(28, campos.Count);
    Assert.Equal(2, _handler.Chamadas.Count);
    Assert.Equal("https://jira.exemplo.test/rest/api/2/issue/createmeta/CESBHPLATSEGE/issuetypes?maxResults=200&startAt=0", _handler.Chamadas[0].Url);
    Assert.Equal("https://jira.exemplo.test/rest/api/2/issue/createmeta/CESBHPLATSEGE/issuetypes/10027?maxResults=200&startAt=0", _handler.Chamadas[1].Url);
    Assert.All(_handler.Chamadas, c => Assert.Equal(HttpMethod.Get, c.Metodo));
  }

  [Fact]
  public async Task CreateMeta_PaginaQuandoOJiraDevolveMenosQueOTotal()
  {
    // 65 tipos no Jira, entregues em duas páginas (a fixture real tem a primeira, com o Defeito)
    var pagina2 = "{\"startAt\":50,\"total\":65,\"isLast\":true,\"values\":[{\"id\":\"99\",\"name\":\"Outro (Sub-tarefa)\",\"subtask\":true}]}";
    _handler.Responder = (req, _) => req.RequestUri!.Query.Contains("startAt=0")
      ? Json(HttpStatusCode.OK, Fixture("real-createmeta-CESBHPLATSEGE-issuetypes.json"))
      : Json(HttpStatusCode.OK, pagina2);

    var tipos = await Cliente().TiposSubtarefaAsync("CESBHPLATSEGE");

    Assert.Equal(2, _handler.Chamadas.Count);
    Assert.Contains("startAt=50", _handler.Chamadas[1].Url);
    Assert.Contains("Outro (Sub-tarefa)", tipos);
    Assert.Contains("Defeito (Sub-tarefa)", tipos);
    Assert.DoesNotContain("Épico", tipos);
  }

  [Fact]
  public async Task CreateMeta_TipoInexistente_ErroDeValidacaoSemCairNoFallback()
  {
    _handler.Responder = (_, _) => Json(HttpStatusCode.OK, Fixture("real-createmeta-CESBHPLATSEGE-issuetypes.json").Replace("\"isLast\": false", "\"isLast\": true"));

    var ex = await Assert.ThrowsAsync<JiraException>(() => Cliente().CreateMetaAsync("CESBHPLATSEGE", "Tipo Que Não Existe"));

    Assert.Equal(TipoErroJira.Validacao, ex.Tipo);
    Assert.Contains("Tipo Que Não Existe", ex.Mensagem);
    Assert.DoesNotContain(_handler.Chamadas, c => c.Url.Contains("projectKeys"));
  }

  [Fact]
  public async Task CreateMeta_RotaNovaInexistente_UsaOFormatoAntigo()
  {
    _handler.Responder = (req, _) => req.RequestUri!.AbsolutePath.EndsWith("/createmeta")
      ? Json(HttpStatusCode.OK, "{\"projects\":[{\"issuetypes\":[{\"id\":\"7\",\"name\":\"Defeito (Sub-tarefa)\",\"subtask\":true,\"fields\":{\"customfield_10030\":{\"required\":true,\"name\":\"Identificador\",\"schema\":{\"type\":\"option\"},\"allowedValues\":[{\"id\":\"1\",\"value\":\"A\"}]}}}]}]}")
      : Json(HttpStatusCode.NotFound, "{\"errorMessages\":[\"nao existe\"]}");

    var campos = await Cliente().CreateMetaAsync("CESBHPLATSEGE", "Defeito (Sub-tarefa)");

    Assert.Equal("customfield_10030", Assert.Single(campos).Id);
    Assert.Contains("issuetypeNames=Defeito (Sub-tarefa)&", Uri.UnescapeDataString(_handler.Chamadas.Last().Url));
    Assert.Contains("expand=projects.issuetypes.fields", _handler.Chamadas.Last().Url);
  }

  [Fact]
  public async Task CreateMeta_ChaveDeProjetoInvalida_NaoChamaOJira()
  {
    await Assert.ThrowsAsync<JiraException>(() => Cliente().CreateMetaAsync("../etc", "Defeito"));
    Assert.Empty(_handler.Chamadas);
  }

  [Fact]
  public void ErrosJira_LeCorpo400TipicoDoJira()
  {
    var erros = ErrosJira.Ler("{\"errorMessages\":[],\"errors\":{\"customfield_10030\":\"Identificador é obrigatório.\"}}");

    Assert.Empty(erros.Mensagens);
    var campo = Assert.Single(erros.Campos);
    Assert.Equal("customfield_10030", campo.Key);
    Assert.Equal("Identificador é obrigatório.", campo.Value);
  }

  [Fact]
  public void ErrosJira_LeVariosCamposEMensagensGerais()
  {
    var erros = ErrosJira.Ler("{\"errorMessages\":[\"Falha geral\"],\"errors\":{\"customfield_10030\":\"a\",\"customfield_10092\":\"b\",\"summary\":\"c\"}}");

    Assert.Equal(new[] { "Falha geral" }, erros.Mensagens.ToArray());
    Assert.Equal(new[] { "customfield_10030", "customfield_10092", "summary" }, erros.Campos.Keys.ToArray());
  }

  [Theory]
  [InlineData("")]
  [InlineData("<html>erro</html>")]
  [InlineData("[]")]
  [InlineData("{\"message\":\"x\"}")]
  public void ErrosJira_CorpoSemErrors_EVazio(string corpo)
  {
    var erros = ErrosJira.Ler(corpo);
    Assert.Empty(erros.Campos);
  }

  [Fact]
  public async Task Erro400SemErrors_ContinuaSendoValidacaoSemCampos()
  {
    _handler.Responder = (_, _) => Json(HttpStatusCode.BadRequest, "{\"errorMessages\":[\"Tipo de issue inválido\"],\"errors\":{}}");

    var ex = await Assert.ThrowsAsync<JiraException>(() => Cliente().CriarIssueAsync(new JsonObject()));

    Assert.Equal(400, ex.Status);
    Assert.Empty(ex.Erros.Campos);
    Assert.Contains("Tipo de issue inválido", ex.Mensagem);
  }
}
