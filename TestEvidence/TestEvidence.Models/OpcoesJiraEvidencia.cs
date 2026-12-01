namespace TestEvidence.Models;

/// <summary>Opções do TestEvidence ligadas ao Jira. A conexão em si (URL, token, headers) é do apps-cm.</summary>
public sealed class OpcoesJiraEvidencia
{
  public bool UsarPassosComoEtapas { get; set; } = true;

  // ---------- fase 3: defeito ----------

  public string TipoSubtarefaDefeito { get; set; } = "Defeito (Sub-tarefa)";
  public List<string> LabelsDefeito { get; set; } = new() { "TestEvidence" };
  public bool AnexarDocumentoWord { get; set; } = true;

  /// <summary>Chave = "{projectKey}|{issuetype}"; valor = JSON do trecho de "fields" que a QA já respondeu.</summary>
  public Dictionary<string, string> CamposSalvosDefeito { get; set; } = new();

  /// <summary>
  /// Valores sugeridos para os campos obrigatórios que o Jira pedir: só pré-preenchem a tela, a QA confirma ou troca.
  /// Chave = nome do campo no Jira; valor = texto da opção ("Pai > Filho" nos campos em cascata) ou texto livre.
  /// Os padrões vêm do teste real no projeto CESBHPLATSEGE (01/12/2026).
  /// </summary>
  public Dictionary<string, string> SugestoesCamposDefeito { get; set; } = new()
  {
    ["Identificador"] = "Teste Sistêmico",
    ["Tipo do Defeito"] = "Funcionalidade > Defeito de regra de negócio"
  };
}
