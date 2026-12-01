namespace TestEvidence.Services.Jira;

/// <summary>Opção de um campo de seleção. Em cascata, as opções do segundo nível ficam em Filhos.</summary>
public sealed record OpcaoCampo(string Id, string Texto, IReadOnlyList<OpcaoCampo> Filhos)
{
  public OpcaoCampo(string id, string texto) : this(id, texto, Array.Empty<OpcaoCampo>()) { }

  public override string ToString() => Texto;
}

/// <summary>Metadados de um campo da criação de issue (createmeta).</summary>
public sealed record CampoMeta(
  string Id,
  string Nome,
  bool Obrigatorio,
  string Tipo,                                  // schema.type: string, option, array, option-with-child...
  string ItemTipo,                              // schema.items
  string Custom,                                // schema.custom (vazio nos campos de sistema)
  IReadOnlyList<OpcaoCampo> ValoresPermitidos,  // sem as opções disabled
  OpcaoCampo? Padrao)                           // defaultValue, quando houver
{
  /// <summary>Campo de texto longo (textarea).</summary>
  public bool MultiLinha => Custom.EndsWith(":textarea", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Tipo de item (issue type) do projeto.</summary>
public sealed record TipoIssueMeta(string Id, string Nome, bool Subtarefa);

/// <summary>Resposta de POST /rest/api/2/issue.</summary>
public sealed record IssueCriada(string Chave, string Id, string Self);
