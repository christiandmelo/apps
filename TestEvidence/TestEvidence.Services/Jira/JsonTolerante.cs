using System.Text.Json;

namespace TestEvidence.Services.Jira;

/// <summary>Leitura de JSON que tolera campos ausentes, null ou de outro tipo.</summary>
internal static class JsonTolerante
{
  public static JsonElement? Prop(this JsonElement e, string nome)
  {
    if (e.ValueKind != JsonValueKind.Object) return null;
    foreach (var p in e.EnumerateObject())
      if (string.Equals(p.Name, nome, StringComparison.OrdinalIgnoreCase))
        return p.Value.ValueKind == JsonValueKind.Null ? null : p.Value;
    return null;
  }

  public static string Str(this JsonElement e, string nome)
  {
    var v = e.Prop(nome);
    return v is null ? "" : TextoDe(v.Value);
  }

  public static string TextoDe(JsonElement v) => v.ValueKind switch
  {
    JsonValueKind.String => v.GetString() ?? "",
    JsonValueKind.Number => v.GetRawText(),
    JsonValueKind.True => "true",
    JsonValueKind.False => "false",
    // status/tipo costumam vir como objeto { "name": "..." }
    JsonValueKind.Object => v.Str("name") is { Length: > 0 } n ? n : v.Str("value"),
    _ => ""
  };

  public static long Long(this JsonElement e, string nome)
  {
    var v = e.Prop(nome);
    if (v is null) return 0;
    if (v.Value.ValueKind == JsonValueKind.Number && v.Value.TryGetInt64(out var n)) return n;
    return long.TryParse(TextoDe(v.Value), out var s) ? s : 0;
  }

  public static IEnumerable<JsonElement> Itens(this JsonElement? e) =>
    e is { ValueKind: JsonValueKind.Array } a ? a.EnumerateArray() : Enumerable.Empty<JsonElement>();
}
