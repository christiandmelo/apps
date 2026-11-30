using TestEvidence.Models;

namespace TestEvidence.Services.Jira;

public sealed record UsuarioJira(string Nome, string NomeExibicao, string Email);

/// <summary>Dados da issue que o importador usa. DescricaoWiki ainda está em wiki markup.</summary>
public sealed record IssueJira(
  long Id, string Chave, string Titulo, string ProjetoChave, string ProjetoNome,
  string DescricaoWiki, string Status, string TipoIssue);

public sealed record CasoTesteResumo(string Chave, string Nome, string Status);

public sealed record CasoTeste(
  string Chave, string Nome, string Objetivo, string PreCondicao, string Status,
  IReadOnlyList<PassoCasoTeste> Passos, IReadOnlyList<string> IssueLinks);

/// <summary>Resultado de importar uma tarefa (ou um caso digitado direto).</summary>
public sealed record TarefaImportada(
  string Chave, string Titulo, string ProjetoChave, string ProjetoNome, string Descricao,
  string Url, long IssueId, IReadOnlyList<CasoTesteResumo> Casos)
{
  /// <summary>Preenchido quando a QA digitou a chave de um caso (...-T123): a UI pode pré-selecioná-lo.</summary>
  public CasoTeste? CasoDigitado { get; init; }
}
