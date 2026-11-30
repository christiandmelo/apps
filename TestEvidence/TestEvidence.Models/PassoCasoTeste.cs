namespace TestEvidence.Models;

/// <summary>Passo de um caso de teste do Zephyr Scale, gravado na sessão.</summary>
public sealed class PassoCasoTeste
{
  public int Ordem { get; set; }
  public string Descricao { get; set; } = "";
  public string DadosTeste { get; set; } = "";
  public string ResultadoEsperado { get; set; } = "";
}
