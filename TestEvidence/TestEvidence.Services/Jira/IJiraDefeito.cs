using System.Text.Json.Nodes;

namespace TestEvidence.Services.Jira;

/// <summary>O que o RegistradorDefeito precisa do Jira. O JiraClient implementa; os testes usam um falso.</summary>
public interface IJiraDefeito
{
  Task<IssueCriada> CriarIssueAsync(JsonObject fields, CancellationToken ct = default);

  Task AnexarAsync(string chave, string caminho, string nomeNoJira, CancellationToken ct = default);
}
