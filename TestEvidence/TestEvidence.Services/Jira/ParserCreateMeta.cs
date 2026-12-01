using System.Text.Json;

namespace TestEvidence.Services.Jira;

/// <summary>Lê as respostas de createmeta do Jira (rota nova 8.4+/DC e a antiga). Funções puras: sem rede.</summary>
public static class ParserCreateMeta
{
  /// <summary>GET .../createmeta/{projeto}/issuetypes → {values:[{id,name,subtask}]}.</summary>
  public static IReadOnlyList<TipoIssueMeta> Tipos(JsonElement json) => Tipos(json.Prop("values").Itens());

  /// <summary>Mesmo formato, já com os itens de "values" (várias páginas juntas).</summary>
  public static IReadOnlyList<TipoIssueMeta> Tipos(IEnumerable<JsonElement> valores) =>
    valores.Select(t => new TipoIssueMeta(t.Str("id"), t.Str("name"), IsTrue(t, "subtask"))).Where(t => t.Nome.Length > 0).ToList();

  /// <summary>GET .../createmeta/{projeto}/issuetypes/{id} → {values:[{fieldId,name,required,schema,allowedValues,...}]}.</summary>
  public static IReadOnlyList<CampoMeta> Campos(JsonElement json) => Campos(json.Prop("values").Itens());

  public static IReadOnlyList<CampoMeta> Campos(IEnumerable<JsonElement> valores) =>
    valores.Select(CampoDeValor).Where(c => c.Id.Length > 0).ToList();

  /// <summary>Formato antigo: {projects:[{issuetypes:[{name,subtask,fields:{id:{...}}}]}]}.</summary>
  public static IReadOnlyList<CampoMeta> CamposLegado(JsonElement json, string nomeTipo)
  {
    foreach (var tipo in ElementosLegado(json))
    {
      if (!string.Equals(tipo.Str("name"), nomeTipo, StringComparison.OrdinalIgnoreCase)) continue;
      var lista = new List<CampoMeta>();
      if (tipo.Prop("fields") is { ValueKind: JsonValueKind.Object } campos)
        foreach (var c in campos.EnumerateObject())
        {
          var meta = CampoDeValor(c.Value, c.Name);
          if (meta.Id.Length > 0) lista.Add(meta);
        }
      return lista;
    }
    return Array.Empty<CampoMeta>();
  }

  /// <summary>Tipos do formato antigo (createmeta?projectKeys=X&amp;expand=projects.issuetypes).</summary>
  public static IReadOnlyList<TipoIssueMeta> TiposLegado(JsonElement json) =>
    ElementosLegado(json).Select(t => new TipoIssueMeta(t.Str("id"), t.Str("name"), IsTrue(t, "subtask"))).ToList();

  /// <summary>Procura o tipo pelo nome, sem diferenciar maiúsculas/minúsculas e espaços nas pontas.</summary>
  public static TipoIssueMeta? Achar(IEnumerable<TipoIssueMeta> tipos, string nome) =>
    tipos.FirstOrDefault(t => string.Equals(t.Nome.Trim(), (nome ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

  // ---------- internos ----------

  private static IEnumerable<JsonElement> ElementosLegado(JsonElement json)
  {
    foreach (var projeto in json.Prop("projects").Itens())
      foreach (var tipo in projeto.Prop("issuetypes").Itens())
        yield return tipo;
  }

  private static bool IsTrue(JsonElement e, string nome) =>
    e.Prop(nome) is { ValueKind: JsonValueKind.True };

  private static CampoMeta CampoDeValor(JsonElement v) => CampoDeValor(v, v.Str("fieldId"));

  private static CampoMeta CampoDeValor(JsonElement v, string id)
  {
    if (id.Length == 0) id = v.Str("key");
    var schema = v.Prop("schema") ?? default;
    var permitidos = v.Prop("allowedValues").Itens()
      .Select(Opcao).OfType<OpcaoCampo>().ToList();
    OpcaoCampo? padrao = null;
    if (v.Prop("defaultValue") is { ValueKind: JsonValueKind.Object } d && Opcao(d) is { } o && !IsTrue(d, "disabled"))
      padrao = o;
    return new CampoMeta(
      id, v.Str("name"), IsTrue(v, "required"),
      schema.Str("type"), schema.Str("items"), schema.Str("custom"),
      permitidos, padrao);
  }

  /// <summary>Opção do Jira ({id, value|name, disabled, children}); null se estiver desabilitada ou sem id.</summary>
  private static OpcaoCampo? Opcao(JsonElement o)
  {
    if (o.ValueKind != JsonValueKind.Object || IsTrue(o, "disabled")) return null;
    var id = o.Str("id");
    if (id.Length == 0) return null;
    var texto = o.Str("value") is { Length: > 0 } t ? t : o.Str("name");
    var filhos = o.Prop("children").Itens().Select(Opcao).OfType<OpcaoCampo>().ToList();
    return new OpcaoCampo(id, texto.Length > 0 ? texto : id, filhos);
  }
}
