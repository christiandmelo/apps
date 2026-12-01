using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AppsCm.Compartilhado;

namespace TestEvidence.Services.Jira;

/// <summary>
/// Cliente do Jira Data Center + Zephyr Scale Server. A conexão (URL, token, headers) é do apps-cm (ConexaoJira);
/// aqui só se lê. O token nunca vai para mensagem, log, ToString ou exceção.
///
/// ETAPA 0 (docs/FASE-2-JIRA-ZEPHYR.md), feita em 01/12/2026 no jiraproducao com a CESBHPLATSEGE-658:
///   principal: GET /rest/atm/1.0/testcase/search?query=issueKeys IN ("{chave}")&amp;fields=...  → FUNCIONA (200, array de casos)
///   fallback : GET /rest/tests/1.0/issuelink/{issueId}/testcases  + GET /rest/atm/1.0/testcase/{key} para cada caso
///              → não foi preciso nem testado; fica para outra versão do plugin (formato da resposta presumido).
/// Respostas reais em docs/exemplos-jira/real-*.json.
/// </summary>
public sealed class JiraClient : IJiraDefeito
{
  private const string CamposCaso = "key,name,objective,precondition,status,testScript";
  private static readonly Regex ChaveIssue = new(@"^[A-Za-z][A-Za-z0-9_]*-\d+$", RegexOptions.Compiled);
  private static readonly Regex ChaveCaso = new(@"^[A-Za-z][A-Za-z0-9_]*-T\d+$", RegexOptions.Compiled);
  private static readonly Regex ChaveProjeto = new(@"^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);
  private const int ItensPorPagina = 200;   // o padrão do Jira é 50; o createmeta de um projeto passa disso

  // Um HttpClient reaproveitado enquanto a "assinatura" da conexão não muda.
  private static readonly object Trava = new();
  private static string? _assinatura;
  private static HttpClient? _http;

  private readonly HttpClient _cliente;
  private readonly string _token;

  private JiraClient(HttpClient cliente, string urlBase, string token, TimeSpan timeout)
  {
    _cliente = cliente;
    _token = token;
    UrlBase = urlBase;
    Timeout = timeout;
  }

  /// <summary>URL do Jira sem a barra final.</summary>
  public string UrlBase { get; }

  public TimeSpan Timeout { get; }

  /// <summary>Cria o cliente a partir da conexão compartilhada. Falha com Validacao se o Jira não estiver configurado.</summary>
  public static JiraClient De(ConexaoJira conexao)
  {
    var token = conexao.Token();
    if (!ConexaoJira.UrlValida(conexao.Url) || token == null)
      throw new JiraException(TipoErroJira.Validacao, "Jira não configurado. Configure em apps-cm → Configurações.");

    var urlBase = conexao.Url.Trim().TrimEnd('/');
    var timeout = TimeSpan.FromSeconds(Math.Clamp(conexao.TimeoutSegundos, 1, 600));
    var headers = conexao.Headers();
    var assinatura = Assinatura(urlBase, token, headers, conexao.VerificarSsl, timeout);

    lock (Trava)
    {
      if (_http == null || _assinatura != assinatura)
      {
        // o cliente antigo não é descartado: pode haver requisição em andamento; o GC cuida dele
        _http = CriarHttp(token, headers, conexao.VerificarSsl, timeout);
        _assinatura = assinatura;
      }
      return new JiraClient(_http, urlBase, token, timeout);
    }
  }

  /// <summary>Cliente sobre um HttpClient já pronto (testes com um HttpMessageHandler falso).</summary>
  internal static JiraClient ParaTeste(HttpClient http, string urlBase, string token) =>
    new(http, urlBase.Trim().TrimEnd('/'), token, TimeSpan.FromSeconds(30));

  public override string ToString() => $"JiraClient({UrlBase})";

  private static string Assinatura(string url, string token, IReadOnlyDictionary<string, string> headers, bool ssl, TimeSpan timeout)
  {
    var sb = new StringBuilder();
    sb.Append(url).Append('\n').Append(token).Append('\n').Append(ssl).Append('\n').Append(timeout.TotalSeconds);
    foreach (var h in headers.OrderBy(h => h.Key, StringComparer.OrdinalIgnoreCase))
      sb.Append('\n').Append(h.Key.ToLowerInvariant()).Append('=').Append(h.Value);
    return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())));
  }

  private static HttpClient CriarHttp(string token, IReadOnlyDictionary<string, string> headers, bool verificarSsl, TimeSpan timeout)
  {
    var handler = new HttpClientHandler();
    if (!verificarSsl)
      handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

    var http = new HttpClient(handler) { Timeout = timeout };
    foreach (var h in headers)
    {
      // Authorization e Accept são definidos abaixo; o resto (User-Agent, origin...) vem da conexão
      if (h.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase) || h.Key.Equals("Accept", StringComparison.OrdinalIgnoreCase)) continue;
      http.DefaultRequestHeaders.TryAddWithoutValidation(h.Key, h.Value);
    }
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    return http;
  }

  // ---------- operações ----------

  public async Task<UsuarioJira> MyselfAsync(CancellationToken ct = default)
  {
    var json = await GetJsonAsync("/rest/api/2/myself", ct);
    return new UsuarioJira(json.Str("name"), json.Str("displayName"), json.Str("emailAddress"));
  }

  public async Task<IssueJira> ObterIssueAsync(string chave, CancellationToken ct = default)
  {
    chave = NormalizarChave(chave, ChaveIssue, "tarefa");
    var json = await GetJsonAsync($"/rest/api/2/issue/{chave}?fields=summary,project,description,status,issuetype", ct);
    var campos = json.Prop("fields") ?? default;
    var projeto = campos.Prop("project") ?? default;
    return new IssueJira(
      json.Long("id"),
      json.Str("key") is { Length: > 0 } k ? k : chave,
      campos.Str("summary"),
      projeto.Str("key"),
      projeto.Str("name"),
      campos.Str("description"),
      campos.Str("status"),
      campos.Str("issuetype"));
  }

  /// <summary>Casos de teste do Zephyr vinculados à issue. Tenta a rota principal; com 404 ou resposta inválida usa o fallback.</summary>
  public async Task<IReadOnlyList<CasoTesteResumo>> CasosDaIssueAsync(string chave, long issueId, CancellationToken ct = default)
  {
    chave = NormalizarChave(chave, ChaveIssue, "tarefa");
    try
    {
      var consulta = Uri.EscapeDataString($"issueKeys IN (\"{chave}\")");
      var json = await GetJsonAsync($"/rest/atm/1.0/testcase/search?query={consulta}&fields={CamposCaso}", ct);
      if (json.ValueKind != JsonValueKind.Array)
        throw new JiraException(TipoErroJira.RespostaInvalida, "Resposta inesperada do Jira (verifique URL e headers).");
      return json.EnumerateArray().Select(ParserZephyr.Resumo).Where(c => c.Chave.Length > 0).ToList();
    }
    catch (JiraException ex) when (ex.Tipo is TipoErroJira.NaoEncontrado or TipoErroJira.RespostaInvalida && issueId > 0)
    {
      return await CasosPeloFallbackAsync(issueId, ct);
    }
  }

  public async Task<CasoTeste> ObterCasoTesteAsync(string chaveCaso, CancellationToken ct = default)
  {
    chaveCaso = NormalizarChave(chaveCaso, ChaveCaso, "caso de teste");
    var json = await GetJsonAsync($"/rest/atm/1.0/testcase/{chaveCaso}", ct);
    return ParserZephyr.Caso(json);
  }

  private async Task<IReadOnlyList<CasoTesteResumo>> CasosPeloFallbackAsync(long issueId, CancellationToken ct)
  {
    var json = await GetJsonAsync($"/rest/tests/1.0/issuelink/{issueId}/testcases", ct);

    // formato presumido: array (ou objeto com um array) de chaves ou de objetos com a chave do caso
    JsonElement? lista = json.ValueKind == JsonValueKind.Array ? json : null;
    if (lista == null)
      foreach (var nome in new[] { "testCases", "testcases", "results", "values" })
        if (json.Prop(nome) is { ValueKind: JsonValueKind.Array } a) { lista = a; break; }

    var casos = new List<CasoTesteResumo>();
    foreach (var item in lista.Itens())
    {
      var chaveCaso = item.ValueKind == JsonValueKind.Object
        ? (item.Str("key") is { Length: > 0 } k ? k : item.Str("testCaseKey"))
        : JsonTolerante.TextoDe(item);
      if (!ChaveCaso.IsMatch(chaveCaso)) continue;
      var caso = await ObterCasoTesteAsync(chaveCaso, ct);
      casos.Add(new CasoTesteResumo(caso.Chave, caso.Nome, caso.Status));
    }
    return casos;
  }

  // ---------- fase 3: defeito ----------

  /// <summary>POST /rest/api/2/issue com {"fields": ...}. Um 400 vira JiraException (Validacao) com Erros por campo.</summary>
  public async Task<IssueCriada> CriarIssueAsync(JsonObject fields, CancellationToken ct = default)
  {
    var corpo = new JsonObject { ["fields"] = fields.DeepClone() }.ToJsonString();
    var json = await EnviarJsonAsync(
      c => c.PostAsync(UrlBase + "/rest/api/2/issue", new StringContent(corpo, Encoding.UTF8, "application/json"), ct), ct);
    var chave = json.Str("key");
    if (chave.Length == 0)
      throw new JiraException(TipoErroJira.RespostaInvalida, "O Jira não devolveu a chave da issue criada.");
    return new IssueCriada(chave, json.Str("id"), json.Str("self"));
  }

  /// <summary>POST /rest/api/2/issue/{chave}/attachments (multipart, campo "file"). Sem X-Atlassian-Token o Jira responde 403.</summary>
  public async Task AnexarAsync(string chave, string caminho, string nomeNoJira, CancellationToken ct = default)
  {
    chave = NormalizarChave(chave, ChaveIssue, "tarefa");
    if (!File.Exists(caminho))
      throw new FileNotFoundException("Arquivo do anexo não encontrado.", caminho);

    await EnviarJsonAsync(async c =>
    {
      await using var arquivo = File.OpenRead(caminho);
      using var conteudo = new StreamContent(arquivo);
      conteudo.Headers.ContentType = new MediaTypeHeaderValue(TipoMime(nomeNoJira));
      using var form = new MultipartFormDataContent();
      form.Add(conteudo, "file", nomeNoJira);
      using var req = new HttpRequestMessage(HttpMethod.Post, $"{UrlBase}/rest/api/2/issue/{chave}/attachments") { Content = form };
      req.Headers.TryAddWithoutValidation("X-Atlassian-Token", "no-check");
      return await c.SendAsync(req, ct);
    }, ct);
  }

  /// <summary>Campos da tela de criação do tipo informado. Rota nova (8.4+/DC) e, se ela não existir, a antiga.</summary>
  public async Task<IReadOnlyList<CampoMeta>> CreateMetaAsync(string projectKey, string issuetype, CancellationToken ct = default)
  {
    projectKey = NormalizarProjeto(projectKey);
    try
    {
      var tipos = ParserCreateMeta.Tipos(await ValoresPaginadosAsync($"/rest/api/2/issue/createmeta/{projectKey}/issuetypes", ct));
      var tipo = ParserCreateMeta.Achar(tipos, issuetype)
        ?? throw new JiraException(TipoErroJira.Validacao, $"O tipo \"{issuetype}\" não existe no projeto {projectKey}. Ajuste em Configurações.");
      var valores = await ValoresPaginadosAsync($"/rest/api/2/issue/createmeta/{projectKey}/issuetypes/{Uri.EscapeDataString(tipo.Id)}", ct);
      return ParserCreateMeta.Campos(valores);
    }
    catch (JiraException ex) when (ex.Tipo is TipoErroJira.NaoEncontrado or TipoErroJira.RespostaInvalida)
    {
      // Jira antigo: sem as rotas por tipo
      var url = $"/rest/api/2/issue/createmeta?projectKeys={projectKey}&issuetypeNames={Uri.EscapeDataString(issuetype)}&expand=projects.issuetypes.fields";
      var campos = ParserCreateMeta.CamposLegado(await GetJsonAsync(url, ct), issuetype);
      if (campos.Count == 0)
        throw new JiraException(TipoErroJira.Validacao, $"O tipo \"{issuetype}\" não existe no projeto {projectKey}, ou você não pode criá-lo.");
      return campos;
    }
  }

  /// <summary>Nomes dos tipos de subtarefa do projeto (subtask == true).</summary>
  public async Task<IReadOnlyList<string>> TiposSubtarefaAsync(string projectKey, CancellationToken ct = default)
  {
    projectKey = NormalizarProjeto(projectKey);
    IReadOnlyList<TipoIssueMeta> tipos;
    try
    {
      tipos = ParserCreateMeta.Tipos(await ValoresPaginadosAsync($"/rest/api/2/issue/createmeta/{projectKey}/issuetypes", ct));
    }
    catch (JiraException ex) when (ex.Tipo is TipoErroJira.NaoEncontrado or TipoErroJira.RespostaInvalida)
    {
      tipos = ParserCreateMeta.TiposLegado(await GetJsonAsync($"/rest/api/2/issue/createmeta?projectKeys={projectKey}", ct));
    }
    return tipos.Where(t => t.Subtarefa).Select(t => t.Nome).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToList();
  }

  /// <summary>Junta as páginas ({values, total, isLast}) de uma rota de createmeta (pede 200 por vez; o padrão do Jira é 50).</summary>
  private async Task<List<JsonElement>> ValoresPaginadosAsync(string caminho, CancellationToken ct)
  {
    var todos = new List<JsonElement>();
    var inicio = 0;
    for (var pagina = 0; pagina < 20; pagina++)
    {
      var json = await GetJsonAsync($"{caminho}?maxResults={ItensPorPagina}&startAt={inicio}", ct);
      var itens = json.Prop("values").Itens().ToList();
      todos.AddRange(itens);
      inicio += itens.Count;
      var total = json.Long("total");
      var ultima = json.Prop("isLast") is { ValueKind: JsonValueKind.True };
      if (itens.Count == 0 || ultima || total <= 0 || inicio >= total) break;
    }
    return todos;
  }

  private static string TipoMime(string nome) => Path.GetExtension(nome).ToLowerInvariant() switch
  {
    ".png" => "image/png",
    ".jpg" or ".jpeg" => "image/jpeg",
    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
    _ => "application/octet-stream"
  };

  private static string NormalizarProjeto(string chave)
  {
    chave = (chave ?? "").Trim().ToUpperInvariant();
    if (!ChaveProjeto.IsMatch(chave))
      throw new JiraException(TipoErroJira.Validacao, $"Chave de projeto inválida: \"{chave}\".");
    return chave;
  }

  // ---------- HTTP e erros ----------

  private static string NormalizarChave(string chave, Regex padrao, string oQue)
  {
    chave = (chave ?? "").Trim().ToUpperInvariant();
    if (!padrao.IsMatch(chave))
      throw new JiraException(TipoErroJira.Validacao, $"Chave de {oQue} inválida: \"{chave}\".");
    return chave;
  }

  private Task<JsonElement> GetJsonAsync(string caminho, CancellationToken ct) =>
    EnviarJsonAsync(c => c.GetAsync(UrlBase + caminho, ct), ct);

  /// <summary>Envia a requisição e devolve o corpo como JSON; traduz falhas de rede e respostas de erro em JiraException.
  /// Resposta de sucesso sem corpo (ex.: 204) vira um objeto vazio.</summary>
  private async Task<JsonElement> EnviarJsonAsync(Func<HttpClient, Task<HttpResponseMessage>> enviar, CancellationToken ct)
  {
    try
    {
      using var resposta = await enviar(_cliente);
      var corpo = await resposta.Content.ReadAsStringAsync(ct);

      if (!resposta.IsSuccessStatusCode) throw ErroHttp(resposta.StatusCode, corpo);

      try
      {
        using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(corpo) ? "{}" : corpo);
        return doc.RootElement.Clone();
      }
      catch (JsonException)
      {
        throw new JiraException(TipoErroJira.RespostaInvalida, "Resposta inesperada do Jira (verifique URL e headers).", Limitar(corpo));
      }
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
    {
      throw new JiraException(TipoErroJira.Indisponivel,
        $"O Jira não respondeu em {Timeout.TotalSeconds:0} s. Verifique a rede/VPN e tente novamente.");
    }
    catch (HttpRequestException ex)
    {
      throw new JiraException(TipoErroJira.Indisponivel,
        "Não foi possível conectar ao Jira. Verifique a rede/VPN e a URL configurada.", Limitar(ex.Message));
    }
  }

  private JiraException ErroHttp(HttpStatusCode status, string corpo)
  {
    var erro = ErroHttpBase(status, corpo);
    return new JiraException(erro.Tipo, erro.Mensagem, erro.Detalhe) { Status = (int)status, Erros = ErrosJira.Ler(corpo) };
  }

  private JiraException ErroHttpBase(HttpStatusCode status, string corpo)
  {
    var codigo = (int)status;
    var detalhe = Limitar(corpo);
    // 403 com página HTML costuma ser o WAF barrando por falta de headers (origin/User-Agent), não o token
    if (status == HttpStatusCode.Forbidden && MotivosDoCorpo(corpo) == null && corpo.TrimStart().StartsWith('<'))
      return new JiraException(TipoErroJira.RespostaInvalida, "O Jira bloqueou a requisição (HTTP 403 com página HTML): verifique os headers extras e a URL nas configurações do apps-cm.", detalhe);
    if (status is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
      return new JiraException(TipoErroJira.Credencial, "Token inválido ou sem permissão.", detalhe);
    if (status == HttpStatusCode.NotFound)
      return new JiraException(TipoErroJira.NaoEncontrado, "Item não encontrado no Jira.", detalhe);
    if (codigo == 429 || codigo >= 500)
      return new JiraException(TipoErroJira.Indisponivel, $"O Jira está indisponível no momento (HTTP {codigo}). Tente novamente.", detalhe);

    var motivos = MotivosDoCorpo(corpo);
    if (motivos == null)
      return new JiraException(TipoErroJira.RespostaInvalida, "Resposta inesperada do Jira (verifique URL e headers).", detalhe);
    return new JiraException(TipoErroJira.Validacao, $"O Jira recusou a requisição: {motivos}", detalhe);
  }

  /// <summary>Junta errorMessages e errors{campo: msg} do corpo de erro; null se o corpo não for JSON.</summary>
  private static string? MotivosDoCorpo(string corpo)
  {
    try
    {
      using var doc = JsonDocument.Parse(corpo);
      var partes = new List<string>();
      foreach (var m in doc.RootElement.Prop("errorMessages").Itens()) partes.Add(JsonTolerante.TextoDe(m));
      if (doc.RootElement.Prop("errors") is { ValueKind: JsonValueKind.Object } erros)
        foreach (var e in erros.EnumerateObject()) partes.Add($"{e.Name}: {JsonTolerante.TextoDe(e.Value)}");
      if (partes.Count == 0 && doc.RootElement.Str("message") is { Length: > 0 } msg) partes.Add(msg);
      partes.RemoveAll(string.IsNullOrWhiteSpace);
      return partes.Count > 0 ? string.Join("; ", partes) : "sem detalhes.";
    }
    catch (JsonException)
    {
      return null;
    }
  }

  private string Limitar(string texto)
  {
    if (_token.Length > 0) texto = texto.Replace(_token, "***");
    texto = texto.Trim();
    return texto.Length <= 2000 ? texto : texto[..2000] + "...";
  }
}
