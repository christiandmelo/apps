using System.Globalization;
using System.Text.Json.Nodes;

namespace TestEvidence.Services.Jira;

/// <summary>O que a QA informou para um campo. Cada tipo de campo usa só a parte que lhe interessa.</summary>
public sealed record ValorCampo
{
  public string? Texto { get; init; }                       // string, number, user (login)
  public DateTimeOffset? Data { get; init; }                // date, datetime
  public string? Id { get; init; }                          // option, priority, 1º nível da cascata
  public string? FilhoId { get; init; }                     // 2º nível da cascata
  public IReadOnlyList<string>? Ids { get; init; }          // array de option/component/version

  public static ValorCampo DeTexto(string? texto) => new() { Texto = texto };
  public static ValorCampo DeData(DateTimeOffset data) => new() { Data = data };
  public static ValorCampo DeOpcao(string? id) => new() { Id = id };
  public static ValorCampo DeCascata(string? pai, string? filho) => new() { Id = pai, FilhoId = filho };
  public static ValorCampo DeOpcoes(IEnumerable<string> ids) => new() { Ids = ids.ToList() };
}

/// <summary>Converte o valor digitado para o JSON que o Jira espera em "fields", conforme o schema do campo.</summary>
public static class ConversorCampo
{
  private static readonly string[] ItensArray = { "option", "component", "version" };

  /// <summary>True se o TestEvidence sabe montar uma tela e o JSON para o campo.</summary>
  public static bool Suporta(CampoMeta campo) => campo.Tipo.ToLowerInvariant() switch
  {
    "string" or "number" or "date" or "datetime" or "option" or "priority" or "user" or "option-with-child" => true,
    "array" => ItensArray.Contains(campo.ItemTipo.ToLowerInvariant()),
    _ => false
  };

  /// <summary>Valor do campo em JSON; null se a QA não preencheu nada. Falha com NotSupportedException para tipo não suportado.</summary>
  public static JsonNode? Converter(CampoMeta campo, ValorCampo valor)
  {
    if (!Suporta(campo))
      throw new NotSupportedException($"Tipo de campo não suportado: {campo.Tipo}.");

    switch (campo.Tipo.ToLowerInvariant())
    {
      case "string":
        return Vazio(valor.Texto) ? null : JsonValue.Create(valor.Texto!);

      case "number":
        return NumeroDe(valor.Texto);

      case "date":
        return valor.Data is { } d ? JsonValue.Create(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) : null;

      case "datetime":
        return valor.Data is { } dh ? JsonValue.Create(IsoComOffset(dh)) : null;

      case "option":
      case "priority":
        return Vazio(valor.Id) ? null : new JsonObject { ["id"] = valor.Id };

      case "user":
        return Vazio(valor.Texto) ? null : new JsonObject { ["name"] = valor.Texto!.Trim() };

      case "option-with-child":
        if (Vazio(valor.Id)) return null;
        var pai = new JsonObject { ["id"] = valor.Id };
        if (!Vazio(valor.FilhoId)) pai["child"] = new JsonObject { ["id"] = valor.FilhoId };
        return pai;

      default: // array
        var ids = (valor.Ids ?? Array.Empty<string>()).Where(i => !Vazio(i)).ToList();
        if (ids.Count == 0) return null;
        var lista = new JsonArray();
        foreach (var id in ids) lista.Add(new JsonObject { ["id"] = id });
        return lista;
    }
  }

  private static bool Vazio(string? s) => string.IsNullOrWhiteSpace(s);

  private static JsonNode? NumeroDe(string? texto)
  {
    if (Vazio(texto)) return null;
    texto = texto!.Trim();
    // com vírgula, o separador decimal é a vírgula (pt-BR: "1.234,56"); sem vírgula vale o ponto ("12.5")
    var primeira = texto.Contains(',') ? CultureInfo.GetCultureInfo("pt-BR") : CultureInfo.InvariantCulture;
    if (!decimal.TryParse(texto, NumberStyles.Number, primeira, out var n)) return null;
    return n == decimal.Truncate(n) && Math.Abs(n) < long.MaxValue ? JsonValue.Create((long)n) : JsonValue.Create(n);
  }

  /// <summary>ISO 8601 no formato que o Jira aceita: 2026-11-23T14:30:00.000-0300.</summary>
  private static string IsoComOffset(DateTimeOffset d)
  {
    var sinal = d.Offset < TimeSpan.Zero ? "-" : "+";
    var o = d.Offset.Duration();
    return d.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture) + $"{sinal}{o.Hours:00}{o.Minutes:00}";
  }
}
