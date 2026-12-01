namespace TestEvidence.Models;

/// <summary>Defeito (subtarefa) criado no Jira a partir de uma sessão.</summary>
public sealed class DefeitoRegistrado
{
  public string Chave { get; set; } = "";

  /// <summary>Link completo para abrir no navegador: {url do Jira}/browse/{chave}.</summary>
  public string Url { get; set; } = "";

  public DateTime CriadoEm { get; set; }

  /// <summary>Caminhos relativos à pasta da sessão ainda não enviados ao Jira.</summary>
  public List<string> ArquivosPendentes { get; set; } = new();

  public List<string> ArquivosEnviados { get; set; } = new();

  /// <summary>Caminho relativo → nome do anexo no Jira (o mesmo usado em !nome.png! na descrição).</summary>
  public Dictionary<string, string> NomesNoJira { get; set; } = new();
}
