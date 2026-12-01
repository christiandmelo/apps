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
  /// Sugestões próprias desta QA para os campos obrigatórios do defeito (sobrepõem as do arquivo de padrões
  /// test-evidence.padroes.json, que vai no instalador). Vazio = usa só os padrões distribuídos.
  /// Chave = nome do campo no Jira; valor = texto da opção ("Pai > Filho" nos campos em cascata) ou texto livre.
  /// </summary>
  public Dictionary<string, string> SugestoesCamposDefeito { get; set; } = new();
}
