using System.Text.RegularExpressions;

namespace TestEvidence.Services.Jira;

/// <summary>Importa uma tarefa do Jira e os casos de teste do Zephyr vinculados a ela.</summary>
public sealed class ImportadorTarefa
{
  private static readonly Regex PadraoCaso = new(@"^[A-Z][A-Z0-9_]*-T\d+$", RegexOptions.Compiled);

  private readonly JiraClient _jira;

  public ImportadorTarefa(JiraClient jira) => _jira = jira;

  /// <summary>True para chaves de caso do Zephyr (ex.: PROJ-T123). Ignora espaços e maiúsculas.</summary>
  public static bool EhChaveDeCaso(string? chave) =>
    PadraoCaso.IsMatch((chave ?? "").Trim().ToUpperInvariant());

  /// <summary>Importa pela chave da tarefa. Se for a chave de um caso (...-T123), busca o caso e usa o primeiro
  /// issueLink como tarefa; sem link, devolve só o caso (Chave vazia, CasoDigitado preenchido).</summary>
  public async Task<TarefaImportada> ImportarAsync(string chave, CancellationToken ct = default)
  {
    chave = (chave ?? "").Trim().ToUpperInvariant();
    if (!EhChaveDeCaso(chave)) return await ImportarTarefaAsync(chave, null, ct);

    var caso = await _jira.ObterCasoTesteAsync(chave, ct);
    var resumo = new CasoTesteResumo(caso.Chave, caso.Nome, caso.Status);

    if (caso.IssueLinks.Count > 0)
    {
      try
      {
        var tarefa = await ImportarTarefaAsync(caso.IssueLinks[0], resumo, ct);
        return tarefa with { CasoDigitado = caso };
      }
      catch (JiraException ex) when (ex.Tipo == TipoErroJira.NaoEncontrado)
      {
        // a tarefa vinculada não existe/visível: segue só com o caso
      }
    }

    var posHifen = caso.Chave.IndexOf("-T", StringComparison.OrdinalIgnoreCase);
    return new TarefaImportada(
      "", caso.Nome, posHifen > 0 ? caso.Chave[..posHifen] : "", "",
      TextoJira.HtmlParaTexto(caso.Objetivo), "", 0, new List<CasoTesteResumo> { resumo })
    {
      CasoDigitado = caso
    };
  }

  public Task<CasoTeste> DetalharCasoAsync(string chaveCaso, CancellationToken ct = default) =>
    _jira.ObterCasoTesteAsync(chaveCaso, ct);

  private async Task<TarefaImportada> ImportarTarefaAsync(string chave, CasoTesteResumo? garantir, CancellationToken ct)
  {
    var issue = await _jira.ObterIssueAsync(chave, ct);
    var casos = (await _jira.CasosDaIssueAsync(issue.Chave, issue.Id, ct)).ToList();
    if (garantir != null && !casos.Any(c => string.Equals(c.Chave, garantir.Chave, StringComparison.OrdinalIgnoreCase)))
      casos.Insert(0, garantir);

    return new TarefaImportada(
      issue.Chave, issue.Titulo, issue.ProjetoChave, issue.ProjetoNome,
      TextoJira.WikiParaTexto(issue.DescricaoWiki),
      $"{_jira.UrlBase}/browse/{issue.Chave}", issue.Id, casos);
  }
}
