using System.Text.Json;

namespace TestEvidence.Services.Jira;

/// <summary>Conteúdo de um corpo de erro 400 do Jira: {"errorMessages":[...],"errors":{"campo":"mensagem"}}.</summary>
public sealed record ErrosJira(IReadOnlyList<string> Mensagens, IReadOnlyDictionary<string, string> Campos)
{
  public static readonly ErrosJira Vazio = new(Array.Empty<string>(), new Dictionary<string, string>());

  /// <summary>Lê o corpo; devolve Vazio se não for JSON ou não trouxer nada.</summary>
  public static ErrosJira Ler(string? corpo)
  {
    if (string.IsNullOrWhiteSpace(corpo)) return Vazio;
    try
    {
      using var doc = JsonDocument.Parse(corpo);
      var mensagens = doc.RootElement.Prop("errorMessages").Itens()
        .Select(JsonTolerante.TextoDe).Where(m => m.Length > 0).ToList();
      var campos = new Dictionary<string, string>(StringComparer.Ordinal);
      if (doc.RootElement.Prop("errors") is { ValueKind: JsonValueKind.Object } erros)
        foreach (var e in erros.EnumerateObject())
          campos[e.Name] = JsonTolerante.TextoDe(e.Value);
      return new ErrosJira(mensagens, campos);
    }
    catch (JsonException)
    {
      return Vazio;
    }
  }
}
