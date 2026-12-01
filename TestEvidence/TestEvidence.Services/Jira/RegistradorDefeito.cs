using System.Text.Json;
using System.Text.Json.Nodes;
using TestEvidence.Models;

namespace TestEvidence.Services.Jira;

/// <summary>O que a QA decidiu na tela de defeito.</summary>
public sealed record PedidoDefeito(
  string Resumo,
  string Descricao,
  IReadOnlyList<Evidencia> Evidencias,
  bool AnexarDocx,
  JsonObject? CamposExtras = null);

public enum SituacaoRegistro
{
  /// <summary>Defeito criado e todos os anexos enviados.</summary>
  Criado,

  /// <summary>O Jira recusou a criação por campos obrigatórios; nada foi criado. A UI pergunta à QA e chama de novo.</summary>
  FaltamCampos,

  /// <summary>Defeito criado (a chave está salva na sessão), mas há anexos pendentes.</summary>
  Parcial
}

public sealed record FalhaAnexo(string Arquivo, string NomeNoJira, string Motivo);

public sealed class ResultadoRegistro
{
  private ResultadoRegistro(SituacaoRegistro situacao) => Situacao = situacao;

  public SituacaoRegistro Situacao { get; }

  public DefeitoRegistrado? Defeito { get; private init; }

  /// <summary>Erros por campo do 400 (só em FaltamCampos).</summary>
  public ErrosJira Erros { get; private init; } = ErrosJira.Vazio;

  public IReadOnlyList<FalhaAnexo> Falhas { get; private init; } = Array.Empty<FalhaAnexo>();

  /// <summary>Aviso que não impede o resultado (ex.: não foi possível gravar a sessão em disco).</summary>
  public string Aviso { get; private init; } = "";

  public static ResultadoRegistro Sucesso(DefeitoRegistrado defeito, string aviso = "") =>
    new(SituacaoRegistro.Criado) { Defeito = defeito, Aviso = aviso };

  public static ResultadoRegistro FaltamCampos(ErrosJira erros) =>
    new(SituacaoRegistro.FaltamCampos) { Erros = erros };

  public static ResultadoRegistro Parcial(DefeitoRegistrado defeito, IReadOnlyList<FalhaAnexo> falhas, string aviso = "") =>
    new(SituacaoRegistro.Parcial) { Defeito = defeito, Falhas = falhas, Aviso = aviso };
}

/// <summary>
/// Cria a subtarefa de defeito no Jira e anexa os prints. A chave do defeito é gravada na sessão logo após a criação,
/// antes de qualquer anexo, e cada anexo enviado é gravado um a um: se o app cair ou a rede cair, nada se perde e
/// o reenvio manda só o que faltou. Não mostra MessageBox.
/// </summary>
public sealed class RegistradorDefeito
{
  /// <summary>Pasta (dentro da sessão) onde o .docx do defeito é gerado antes de ser anexado.</summary>
  public const string PastaDocx = "defeito-tmp";

  private static readonly HashSet<string> CamposFixos = new(StringComparer.OrdinalIgnoreCase)
  {
    "project", "parent", "issuetype", "summary", "description", "labels"
  };

  private readonly IJiraDefeito _jira;
  private readonly string _urlBase;
  private readonly SessaoRepository _repo;
  private readonly OpcoesJiraEvidencia _opcoes;

  public RegistradorDefeito(IJiraDefeito jira, string urlBase, SessaoRepository repo, OpcoesJiraEvidencia opcoes)
  {
    _jira = jira;
    _urlBase = (urlBase ?? "").Trim().TrimEnd('/');
    _repo = repo;
    _opcoes = opcoes;
  }

  /// <summary>True para os campos que o registrador sempre monta (resumo, projeto, tarefa pai...): perguntá-los à QA não resolve.</summary>
  public static bool CampoFixo(string id) => CamposFixos.Contains(id);

  /// <summary>Prefixo da chave da tarefa: "CESBHPLATSEGE-2571" → "CESBHPLATSEGE". Vazio se a chave não tiver o formato.</summary>
  public static string ProjetoDe(string? chave)
  {
    chave = (chave ?? "").Trim().ToUpperInvariant();
    var i = chave.LastIndexOf('-');
    return i > 0 ? chave[..i] : "";
  }

  /// <summary>Chave dos campos lembrados: "{projectKey}|{issuetype}".</summary>
  public static string ChaveCampos(string projectKey, string issuetype) => $"{projectKey.Trim().ToUpperInvariant()}|{issuetype.Trim()}";

  /// <summary>Soma os campos respondidos aos já lembrados do projeto/tipo e devolve o JSON para gravar em CamposSalvosDefeito.</summary>
  public static string MesclarCamposSalvos(string? salvosAtuais, JsonObject novos)
  {
    var todos = LerObjeto(salvosAtuais) ?? new JsonObject();
    foreach (var (nome, valor) in novos)
      if (!CamposFixos.Contains(nome)) todos[nome] = valor?.DeepClone();
    return todos.ToJsonString();
  }

  /// <summary>O objeto "fields" do POST: project, parent, issuetype, summary, description, labels, mais os campos lembrados
  /// do projeto/tipo e os extras do pedido (que prevalecem sobre os lembrados). Os campos fixos nunca são sobrescritos.</summary>
  public JsonObject MontarFields(SessaoEvidencia sessao, PedidoDefeito pedido)
  {
    var projeto = ProjetoDe(sessao.JiraChave);
    if (projeto.Length == 0)
      throw new JiraException(TipoErroJira.Validacao, "Esta evidência não tem a tarefa do Jira. Importe a tarefa para registrar o defeito.");
    var tipo = string.IsNullOrWhiteSpace(_opcoes.TipoSubtarefaDefeito) ? "Defeito (Sub-tarefa)" : _opcoes.TipoSubtarefaDefeito.Trim();

    var fields = new JsonObject
    {
      ["project"] = new JsonObject { ["key"] = projeto },
      ["parent"] = new JsonObject { ["key"] = sessao.JiraChave.Trim().ToUpperInvariant() },
      ["issuetype"] = new JsonObject { ["name"] = tipo },
      ["summary"] = ModeloDefeito.Limitar(pedido.Resumo.Replace("\r", " ").Replace("\n", " ").Trim(), ModeloDefeito.LimiteResumo),
      ["description"] = pedido.Descricao
    };
    var labels = _opcoes.LabelsDefeito.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => l.Trim().Replace(' ', '_')).Distinct().ToList();
    if (labels.Count > 0)
    {
      var lista = new JsonArray();
      foreach (var l in labels) lista.Add(l);
      fields["labels"] = lista;
    }

    if (_opcoes.CamposSalvosDefeito.TryGetValue(ChaveCampos(projeto, tipo), out var salvos) && LerObjeto(salvos) is { } salvosJson)
      Mesclar(fields, salvosJson);
    if (pedido.CamposExtras != null) Mesclar(fields, pedido.CamposExtras);
    return fields;
  }

  public async Task<ResultadoRegistro> RegistrarAsync(SessaoEvidencia sessao, PedidoDefeito pedido,
    IProgress<string>? progresso = null, CancellationToken ct = default)
  {
    var fields = MontarFields(sessao, pedido);

    progresso?.Report("Criando subtarefa...");
    IssueCriada issue;
    try
    {
      issue = await _jira.CriarIssueAsync(fields, ct);
    }
    catch (JiraException ex) when (ex.Status == 400 && ex.Erros.Campos.Count > 0)
    {
      return ResultadoRegistro.FaltamCampos(ex.Erros);
    }

    var defeito = new DefeitoRegistrado
    {
      Chave = issue.Chave,
      Url = $"{_urlBase}/browse/{issue.Chave}",
      CriadoEm = DateTime.Now
    };
    var nomes = ModeloDefeito.Nomes(pedido.Evidencias);
    foreach (var ev in pedido.Evidencias)
    {
      defeito.ArquivosPendentes.Add(ev.ArquivoImagem);
      defeito.NomesNoJira[ev.ArquivoImagem] = nomes[ev.Id];
    }
    if (pedido.AnexarDocx)
    {
      var nomeDocx = ModeloDefeito.NomeDocumento(sessao);
      var relativo = Path.Combine(PastaDocx, nomeDocx);
      defeito.ArquivosPendentes.Add(relativo);
      defeito.NomesNoJira[relativo] = nomeDocx;
    }

    // a chave nunca se perde, mesmo se o app cair nos anexos
    sessao.Defeitos.Add(defeito);
    var aviso = SalvarSessao(sessao);

    return await EnviarPendentesAsync(sessao, defeito, aviso, progresso, ct);
  }

  /// <summary>Repete o envio só com os anexos que ficaram pendentes (sem criar outro defeito).</summary>
  public Task<ResultadoRegistro> ReenviarPendentesAsync(SessaoEvidencia sessao, DefeitoRegistrado defeito,
    IProgress<string>? progresso = null, CancellationToken ct = default) =>
    EnviarPendentesAsync(sessao, defeito, "", progresso, ct);

  private async Task<ResultadoRegistro> EnviarPendentesAsync(SessaoEvidencia sessao, DefeitoRegistrado defeito, string aviso,
    IProgress<string>? progresso, CancellationToken ct)
  {
    var pasta = _repo.PastaDa(sessao);
    var pendentes = defeito.ArquivosPendentes.ToList();
    var falhas = new List<FalhaAnexo>();
    var total = pendentes.Count;

    for (var i = 0; i < pendentes.Count; i++)
    {
      var relativo = pendentes[i];
      var nome = defeito.NomesNoJira.TryGetValue(relativo, out var n) && n.Length > 0 ? n : Path.GetFileName(relativo);

      if (ct.IsCancellationRequested)
      {
        falhas.Add(new FalhaAnexo(relativo, nome, "Envio cancelado."));
        continue;
      }

      progresso?.Report($"Enviando {i + 1} de {total}...");
      try
      {
        var arquivo = Path.Combine(pasta, relativo);
        if (!File.Exists(arquivo) && EhDocx(relativo)) GerarDocx(sessao, pasta, arquivo);
        await _jira.AnexarAsync(defeito.Chave, arquivo, nome, ct);

        defeito.ArquivosPendentes.Remove(relativo);
        defeito.ArquivosEnviados.Add(relativo);
        var falhaAoSalvar = SalvarSessao(sessao);
        if (falhaAoSalvar.Length > 0) aviso = falhaAoSalvar;
      }
      catch (OperationCanceledException) when (ct.IsCancellationRequested)
      {
        falhas.Add(new FalhaAnexo(relativo, nome, "Envio cancelado."));
      }
      catch (Exception ex) when (ex is JiraException or IOException or UnauthorizedAccessException)
      {
        falhas.Add(new FalhaAnexo(relativo, nome, ex.Message));
      }
    }

    if (defeito.ArquivosPendentes.Count > 0)
      return ResultadoRegistro.Parcial(defeito, falhas, aviso);

    LimparDocx(pasta);
    return ResultadoRegistro.Sucesso(defeito, aviso);
  }

  private static bool EhDocx(string relativo) =>
    relativo.StartsWith(PastaDocx + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
    relativo.StartsWith(PastaDocx + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

  private static void GerarDocx(SessaoEvidencia sessao, string pastaSessao, string destino)
  {
    Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
    new DocumentoWordService().Gerar(sessao, pastaSessao, destino);
  }

  private static void LimparDocx(string pastaSessao)
  {
    try
    {
      var pasta = Path.Combine(pastaSessao, PastaDocx);
      if (Directory.Exists(pasta)) Directory.Delete(pasta, recursive: true);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      // arquivo temporário em uso: fica na pasta da sessão, sem afetar nada
    }
  }

  /// <summary>Grava a sessão; falha de I/O não derruba o fluxo (o defeito já existe no Jira). Devolve o aviso, ou vazio.</summary>
  private string SalvarSessao(SessaoEvidencia sessao)
  {
    try
    {
      _repo.Salvar(sessao);
      return "";
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      return $"Não foi possível gravar a sessão em disco: {ex.Message}";
    }
  }

  private static JsonObject? LerObjeto(string? json)
  {
    if (string.IsNullOrWhiteSpace(json)) return null;
    try { return JsonNode.Parse(json) as JsonObject; }
    catch (JsonException) { return null; }
  }

  private static void Mesclar(JsonObject destino, JsonObject origem)
  {
    foreach (var (nome, valor) in origem)
      if (!CamposFixos.Contains(nome) && valor != null) destino[nome] = valor.DeepClone();
  }
}
