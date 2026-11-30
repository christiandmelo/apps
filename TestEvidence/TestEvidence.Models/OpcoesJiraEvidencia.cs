namespace TestEvidence.Models;

/// <summary>Opções do TestEvidence ligadas ao Jira. A conexão em si (URL, token, headers) é do apps-cm.</summary>
public sealed class OpcoesJiraEvidencia
{
  public bool UsarPassosComoEtapas { get; set; } = true;
}
