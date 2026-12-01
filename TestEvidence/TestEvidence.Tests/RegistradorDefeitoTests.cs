using System.Drawing;
using System.Text.Json.Nodes;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Registrador contra um Jira falso e uma pasta temporária: nada de rede, nada dos dados reais do usuário.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class RegistradorDefeitoTests : IDisposable
{
  private sealed class JiraFalso : IJiraDefeito
  {
    public List<JsonObject> Criadas { get; } = new();
    public List<(string Chave, string Nome, bool ArquivoExistia)> Anexos { get; } = new();
    public Func<JsonObject, int, IssueCriada>? AoCriar { get; set; }
    public Func<string, int, bool> FalharAnexo { get; set; } = (_, _) => false;
    private int _tentativasAnexo;

    public Task<IssueCriada> CriarIssueAsync(JsonObject fields, CancellationToken ct = default)
    {
      Criadas.Add((JsonObject)fields.DeepClone());
      var r = AoCriar?.Invoke(fields, Criadas.Count) ?? new IssueCriada("CESBHPLATSEGE-9001", "9001", "https://jira.exemplo.test/rest/api/2/issue/9001");
      return Task.FromResult(r);
    }

    public Task AnexarAsync(string chave, string caminho, string nomeNoJira, CancellationToken ct = default)
    {
      ct.ThrowIfCancellationRequested();
      _tentativasAnexo++;
      if (FalharAnexo(nomeNoJira, _tentativasAnexo))
        throw new JiraException(TipoErroJira.Indisponivel, "O Jira está indisponível no momento (HTTP 503). Tente novamente.");
      Anexos.Add((chave, nomeNoJira, File.Exists(caminho)));
      return Task.CompletedTask;
    }
  }

  private readonly string _raiz = Path.Combine(Path.GetTempPath(), "te-reg-" + Guid.NewGuid().ToString("N"));
  private readonly SessaoRepository _repo;
  private readonly OpcoesJiraEvidencia _opcoes = new();
  private readonly JiraFalso _jira = new();
  private readonly string? _anterior = Environment.GetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta);

  public RegistradorDefeitoTests()
  {
    // o catálogo (usado pelo SessaoRepository.Salvar) aponta para a pasta temporária, nunca para a do usuário
    Environment.SetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta, Path.Combine(_raiz, "compartilhado"));
    _repo = new SessaoRepository(Path.Combine(_raiz, "sessoes"));
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(AppsCm.Compartilhado.PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_raiz, recursive: true); } catch (IOException) { }
  }

  private RegistradorDefeito Registrador() => new(_jira, "https://jira.exemplo.test/", _repo, _opcoes);

  private SessaoEvidencia SessaoComPrints(int quantos = 3)
  {
    var s = _repo.Criar(new SessaoEvidencia
    {
      Tarefa = "CESBHPLATSEGE-2571", Titulo = "Baixa", Cenario = "CESBHPLATSEGE-T45 - Baixa com juros",
      JiraChave = "CESBHPLATSEGE-2571", Etapas = new() { "Passo 1", "Resultado" }
    });
    for (var i = 1; i <= quantos; i++)
    {
      using var bmp = new Bitmap(20, 10);
      var relativo = _repo.AdicionarImagem(s, bmp);
      s.Evidencias.Add(new Evidencia { Ordem = i, Etapa = i == quantos ? "Resultado" : "Passo 1", Legenda = $"print {i}", ArquivoImagem = relativo });
    }
    _repo.Salvar(s);
    return s;
  }

  private static PedidoDefeito Pedido(SessaoEvidencia s, bool docx = false, JsonObject? extras = null) =>
    new("Defeito - Baixa", "descrição", s.Evidencias, docx, extras);

  [Fact]
  public void MontarFields_TemProjetoPaiTipoResumoDescricaoELabels()
  {
    var s = SessaoComPrints(1);

    var f = Registrador().MontarFields(s, Pedido(s));

    Assert.Equal("CESBHPLATSEGE", (string?)f["project"]!["key"]);
    Assert.Equal("CESBHPLATSEGE-2571", (string?)f["parent"]!["key"]);
    Assert.Equal("Defeito (Sub-tarefa)", (string?)f["issuetype"]!["name"]);
    Assert.Equal("Defeito - Baixa", (string?)f["summary"]);
    Assert.Equal("descrição", (string?)f["description"]);
    Assert.Equal("TestEvidence", (string?)f["labels"]![0]);
  }

  [Fact]
  public void MontarFields_JuntaCamposSalvosEExtras_ExtrasPrevalecemEFixosNaoMudam()
  {
    var s = SessaoComPrints(1);
    _opcoes.CamposSalvosDefeito["CESBHPLATSEGE|Defeito (Sub-tarefa)"] =
      "{\"customfield_10030\":{\"id\":\"10270\"},\"customfield_10026\":{\"id\":\"10620\"},\"summary\":\"nao pode\"}";
    var extras = new JsonObject { ["customfield_10030"] = new JsonObject { ["id"] = "11409" }, ["project"] = new JsonObject { ["key"] = "OUTRO" } };

    var f = Registrador().MontarFields(s, Pedido(s, extras: extras));

    Assert.Equal("11409", (string?)f["customfield_10030"]!["id"]);       // o extra vence o salvo
    Assert.Equal("10620", (string?)f["customfield_10026"]!["id"]);       // o salvo entra
    Assert.Equal("Defeito - Baixa", (string?)f["summary"]);              // fixo preservado
    Assert.Equal("CESBHPLATSEGE", (string?)f["project"]!["key"]);
  }

  [Fact]
  public void MontarFields_ResumoLongoOuComQuebrasFicaEmUmaLinhaDe255()
  {
    var s = SessaoComPrints(1);
    var f = Registrador().MontarFields(s, new PedidoDefeito("linha 1\nlinha 2 " + new string('x', 400), "d", s.Evidencias, false));

    var resumo = (string)f["summary"]!;
    Assert.Equal(255, resumo.Length);
    Assert.DoesNotContain('\n', resumo);
  }

  [Fact]
  public void MontarFields_SemTarefaDoJira_Falha()
  {
    var s = SessaoComPrints(1);
    s.JiraChave = "";

    var ex = Assert.Throws<JiraException>(() => Registrador().MontarFields(s, Pedido(s)));
    Assert.Equal(TipoErroJira.Validacao, ex.Tipo);
  }

  [Fact]
  public void ProjetoDe_PegaOPrefixo()
  {
    Assert.Equal("CESBHPLATSEGE", RegistradorDefeito.ProjetoDe("cesbhplatsege-2571"));
    Assert.Equal("", RegistradorDefeito.ProjetoDe("semhifen"));
    Assert.Equal("", RegistradorDefeito.ProjetoDe(null));
  }

  [Fact]
  public void MesclarCamposSalvos_SomaEPreservaOsAnteriores()
  {
    var primeiro = RegistradorDefeito.MesclarCamposSalvos(null, new JsonObject { ["customfield_10030"] = new JsonObject { ["id"] = "11409" } });
    var segundo = RegistradorDefeito.MesclarCamposSalvos(primeiro, new JsonObject
    {
      ["customfield_10092"] = new JsonObject { ["id"] = "11311", ["child"] = new JsonObject { ["id"] = "11313" } },
      ["summary"] = "ignorado"
    });

    Assert.Equal("{\"customfield_10030\":{\"id\":\"11409\"},\"customfield_10092\":{\"id\":\"11311\",\"child\":{\"id\":\"11313\"}}}", segundo);
  }

  [Fact]
  public async Task Registrar_CriaGravaAChaveEEnviaTodosOsAnexos()
  {
    var s = SessaoComPrints(3);

    var r = await Registrador().RegistrarAsync(s, Pedido(s));

    Assert.Equal(SituacaoRegistro.Criado, r.Situacao);
    Assert.Single(_jira.Criadas);
    Assert.Equal("CESBHPLATSEGE-9001", r.Defeito!.Chave);
    Assert.Equal("https://jira.exemplo.test/browse/CESBHPLATSEGE-9001", r.Defeito.Url);
    Assert.Equal(new[] { "evidencia-001.png", "evidencia-002.png", "evidencia-003.png" }, _jira.Anexos.Select(a => a.Nome).ToArray());
    Assert.All(_jira.Anexos, a => Assert.True(a.ArquivoExistia));
    Assert.Empty(r.Defeito.ArquivosPendentes);
    Assert.Equal(3, r.Defeito.ArquivosEnviados.Count);

    // o que está em disco bate com o que está na memória
    var salva = _repo.Carregar(s.Id)!;
    Assert.Equal("CESBHPLATSEGE-9001", Assert.Single(salva.Defeitos).Chave);
    Assert.Empty(salva.Defeitos[0].ArquivosPendentes);
  }

  [Fact]
  public async Task Registrar_ComDocx_GeraOArquivoEAnexaComNomeEvidencia()
  {
    var s = SessaoComPrints(1);

    var r = await Registrador().RegistrarAsync(s, Pedido(s, docx: true));

    Assert.Equal(SituacaoRegistro.Criado, r.Situacao);
    var docx = Assert.Single(_jira.Anexos, a => a.Nome.EndsWith(".docx"));
    Assert.Equal("Evidencia_CESBHPLATSEGE-2571.docx", docx.Nome);
    Assert.True(docx.ArquivoExistia);
    // pasta temporária limpa depois do envio
    Assert.False(Directory.Exists(Path.Combine(_repo.PastaDa(s), RegistradorDefeito.PastaDocx)));
  }

  [Fact]
  public async Task Registrar_Erro400ComCampos_DevolveFaltamCamposSemCriarNemGravar()
  {
    var s = SessaoComPrints(2);
    _jira.AoCriar = (_, _) => throw new JiraException(TipoErroJira.Validacao, "O Jira recusou a requisição")
    {
      Status = 400,
      Erros = ErrosJira.Ler("{\"errorMessages\":[],\"errors\":{\"customfield_10030\":\"Identificador é obrigatório.\",\"customfield_10092\":\"Tipo do Defeito é obrigatório.\"}}")
    };

    var r = await Registrador().RegistrarAsync(s, Pedido(s));

    Assert.Equal(SituacaoRegistro.FaltamCampos, r.Situacao);
    Assert.Equal(new[] { "customfield_10030", "customfield_10092" }, r.Erros.Campos.Keys.OrderBy(k => k).ToArray());
    Assert.Null(r.Defeito);
    Assert.Empty(s.Defeitos);
    Assert.Empty(_jira.Anexos);
  }

  [Fact]
  public async Task Registrar_OutrosErros_SaoLancadosNormalmente()
  {
    var s = SessaoComPrints(1);
    _jira.AoCriar = (_, _) => throw new JiraException(TipoErroJira.Credencial, "Token inválido ou sem permissão.") { Status = 401 };

    var ex = await Assert.ThrowsAsync<JiraException>(() => Registrador().RegistrarAsync(s, Pedido(s)));

    Assert.Equal(TipoErroJira.Credencial, ex.Tipo);
    Assert.Empty(s.Defeitos);
  }

  [Fact]
  public async Task Registrar_400SemCampos_TambemELancado()
  {
    var s = SessaoComPrints(1);
    _jira.AoCriar = (_, _) => throw new JiraException(TipoErroJira.Validacao, "x") { Status = 400, Erros = ErrosJira.Ler("{\"errorMessages\":[\"Tipo inválido\"],\"errors\":{}}") };

    await Assert.ThrowsAsync<JiraException>(() => Registrador().RegistrarAsync(s, Pedido(s)));
  }

  [Fact]
  public async Task Registrar_SegundaTentativaComOsCamposRespondidos_Cria()
  {
    var s = SessaoComPrints(1);
    var identificador = new JsonObject { ["id"] = "11409" };
    _jira.AoCriar = (fields, n) => n == 1
      ? throw new JiraException(TipoErroJira.Validacao, "x") { Status = 400, Erros = ErrosJira.Ler("{\"errors\":{\"customfield_10030\":\"obrigatório\"}}") }
      : new IssueCriada("CESBHPLATSEGE-9002", "9002", "");
    var registrador = Registrador();

    var primeira = await registrador.RegistrarAsync(s, Pedido(s));
    var segunda = await registrador.RegistrarAsync(s, Pedido(s, extras: new JsonObject { ["customfield_10030"] = identificador }));

    Assert.Equal(SituacaoRegistro.FaltamCampos, primeira.Situacao);
    Assert.Equal(SituacaoRegistro.Criado, segunda.Situacao);
    Assert.Equal(2, _jira.Criadas.Count);
    Assert.False(_jira.Criadas[0].ContainsKey("customfield_10030"));
    Assert.Equal("11409", (string?)_jira.Criadas[1]["customfield_10030"]!["id"]);
    Assert.Single(s.Defeitos);
  }

  [Fact]
  public async Task Registrar_AnexoFalha_ChaveFicaSalvaOutrosAnexosSobemEReenviaSoOsPendentes()
  {
    var s = SessaoComPrints(3);
    _jira.FalharAnexo = (nome, _) => nome == "evidencia-002.png";

    var r = await Registrador().RegistrarAsync(s, Pedido(s));

    Assert.Equal(SituacaoRegistro.Parcial, r.Situacao);
    var falha = Assert.Single(r.Falhas);
    Assert.Equal("evidencia-002.png", falha.NomeNoJira);
    Assert.Equal(new[] { "evidencia-001.png", "evidencia-003.png" }, _jira.Anexos.Select(a => a.Nome).ToArray());   // a falha de um não aborta os outros
    Assert.Single(_jira.Criadas);

    // a chave e o que falta estão em disco
    var emDisco = _repo.Carregar(s.Id)!.Defeitos.Single();
    Assert.Equal("CESBHPLATSEGE-9001", emDisco.Chave);
    Assert.Equal(new[] { Path.Combine("img", "002.png") }, emDisco.ArquivosPendentes.ToArray());
    Assert.Equal(2, emDisco.ArquivosEnviados.Count);
    Assert.Equal("evidencia-002.png", emDisco.NomesNoJira[Path.Combine("img", "002.png")]);

    // reenvio: só o pendente, sem criar outro defeito
    _jira.FalharAnexo = (_, _) => false;
    var reenvio = await Registrador().ReenviarPendentesAsync(s, s.Defeitos[0]);

    Assert.Equal(SituacaoRegistro.Criado, reenvio.Situacao);
    Assert.Single(_jira.Criadas);
    Assert.Equal(new[] { "evidencia-001.png", "evidencia-003.png", "evidencia-002.png" }, _jira.Anexos.Select(a => a.Nome).ToArray());
    var final = _repo.Carregar(s.Id)!.Defeitos.Single();
    Assert.Empty(final.ArquivosPendentes);
    Assert.Equal(3, final.ArquivosEnviados.Count);
  }

  [Fact]
  public async Task Registrar_RedeCaiDepoisDoCreate_TudoFicaPendenteEOReenvioCompleta()
  {
    var s = SessaoComPrints(2);
    _jira.FalharAnexo = (_, _) => true;

    var r = await Registrador().RegistrarAsync(s, Pedido(s, docx: true));

    Assert.Equal(SituacaoRegistro.Parcial, r.Situacao);
    Assert.Equal(3, r.Falhas.Count);
    var emDisco = _repo.Carregar(s.Id)!.Defeitos.Single();
    Assert.Equal("CESBHPLATSEGE-9001", emDisco.Chave);
    Assert.Equal(3, emDisco.ArquivosPendentes.Count);

    // recarrega a sessão como se o app tivesse sido reaberto
    var reaberta = _repo.Carregar(s.Id)!;
    _jira.FalharAnexo = (_, _) => false;
    var reenvio = await Registrador().ReenviarPendentesAsync(reaberta, reaberta.Defeitos[0]);

    Assert.Equal(SituacaoRegistro.Criado, reenvio.Situacao);
    Assert.Single(_jira.Criadas);
    Assert.Contains(_jira.Anexos, a => a.Nome == "Evidencia_CESBHPLATSEGE-2571.docx" && a.ArquivoExistia);   // o .docx ficou na pasta da sessão e subiu agora
    Assert.Empty(_repo.Carregar(s.Id)!.Defeitos[0].ArquivosPendentes);
  }

  [Fact]
  public async Task Registrar_Cancelado_DeixaOQueFaltaPendente()
  {
    var s = SessaoComPrints(3);
    using var cts = new CancellationTokenSource();
    _jira.FalharAnexo = (nome, _) =>
    {
      if (nome == "evidencia-001.png") cts.Cancel();   // cancela depois do primeiro envio
      return false;
    };

    var r = await Registrador().RegistrarAsync(s, Pedido(s), null, cts.Token);

    Assert.Equal(SituacaoRegistro.Parcial, r.Situacao);
    Assert.Single(_jira.Criadas);
    Assert.Equal("CESBHPLATSEGE-9001", _repo.Carregar(s.Id)!.Defeitos.Single().Chave);
    Assert.True(r.Defeito!.ArquivosPendentes.Count >= 2);
  }

  [Fact]
  public async Task Registrar_ReportaProgresso()
  {
    var s = SessaoComPrints(2);
    var mensagens = new List<string>();

    await Registrador().RegistrarAsync(s, Pedido(s), new SincronoProgress(mensagens.Add));

    Assert.Equal(new[] { "Criando subtarefa...", "Enviando 1 de 2...", "Enviando 2 de 2..." }, mensagens.ToArray());
  }

  private sealed class SincronoProgress : IProgress<string>
  {
    private readonly Action<string> _acao;
    public SincronoProgress(Action<string> acao) => _acao = acao;
    public void Report(string value) => _acao(value);
  }

  /// <summary>Os fields que o registrador monta para um defeito de CESBHPLATSEGE-2571 com os ids reais da fixture.</summary>
  [Fact]
  public void FieldsDoDefeitoDaCESBHPLATSEGE2571_ComIdentificadorETipoDoDefeitoDaFixture()
  {
    var campos = CreateMetaTests.CamposDoDefeito();
    var identificador = campos.Single(c => c.Id == "customfield_10030");
    var tipoDefeito = campos.Single(c => c.Id == "customfield_10092");
    var teste = identificador.ValoresPermitidos.Single(o => o.Texto == "Teste Sistêmico");
    var funcionalidade = tipoDefeito.ValoresPermitidos.Single(o => o.Texto == "Funcionalidade");
    var regra = funcionalidade.Filhos.Single(o => o.Texto == "Defeito de regra de negócio");

    var extras = new JsonObject
    {
      [identificador.Id] = ConversorCampo.Converter(identificador, ValorCampo.DeOpcao(teste.Id)),
      [tipoDefeito.Id] = ConversorCampo.Converter(tipoDefeito, ValorCampo.DeCascata(funcionalidade.Id, regra.Id))
    };
    var s = new SessaoEvidencia { Tarefa = "CESBHPLATSEGE-2571", JiraChave = "CESBHPLATSEGE-2571" };
    var fields = Registrador().MontarFields(s, new PedidoDefeito("Defeito - Exemplo", "h3. Caso de teste\nX", new List<Evidencia>(), false, extras));

    Assert.Equal(
      "{\"project\":{\"key\":\"CESBHPLATSEGE\"},\"parent\":{\"key\":\"CESBHPLATSEGE-2571\"},\"issuetype\":{\"name\":\"Defeito (Sub-tarefa)\"}," +
      "\"summary\":\"Defeito - Exemplo\",\"description\":\"h3. Caso de teste\\nX\",\"labels\":[\"TestEvidence\"]," +
      "\"customfield_10030\":{\"id\":\"11409\"},\"customfield_10092\":{\"id\":\"11311\",\"child\":{\"id\":\"11313\"}}}",
      fields.ToJsonString());
  }
}
