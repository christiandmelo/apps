namespace TestEvidence.Models;

/// <summary>Regras para trabalhar com vários cenários (sessões) da mesma tarefa: agrupar, derivar um novo cenário e consolidar o resultado.</summary>
public static class CenariosDaTarefa
{
  /// <summary>Chave de comparação da tarefa: sem espaços e sem diferenciar maiúsculas de minúsculas.</summary>
  public static string ChaveTarefa(string? tarefa) =>
    string.Concat((tarefa ?? "").Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();

  public static bool MesmaTarefa(SessaoEvidencia a, SessaoEvidencia b) => ChaveTarefa(a.Tarefa) == ChaveTarefa(b.Tarefa);

  /// <summary>
  /// Sessão nova para outro cenário da mesma tarefa. Copia Tarefa, Cliente, Projeto, Título, Requisito, Ambiente, Testador,
  /// Etapas e o vínculo com a tarefa do Jira; não copia cenário, caso de teste, passos, evidências, resultado, observações, datas nem status.
  /// </summary>
  public static SessaoEvidencia NovoCenarioDe(SessaoEvidencia origem)
  {
    var etapas = origem.Etapas.Count > 0 ? new List<string>(origem.Etapas) : new List<string> { "Antes", "Execução", "Resultado" };
    return new SessaoEvidencia
    {
      Tarefa = origem.Tarefa,
      ClienteId = origem.ClienteId,
      Cliente = origem.Cliente,
      ProjetoId = origem.ProjetoId,
      Projeto = origem.Projeto,
      Titulo = origem.Titulo,
      Requisito = origem.Requisito,
      Ambiente = origem.Ambiente,
      Testador = origem.Testador,
      Etapas = etapas,
      EtapaAtual = etapas[0],
      JiraChave = origem.JiraChave,
      JiraUrlIssue = origem.JiraUrlIssue
    };
  }

  /// <summary>Primeira linha não vazia do texto, aparada; vazio se não houver.</summary>
  public static string PrimeiraLinha(string? texto)
  {
    foreach (var linha in (texto ?? "").Replace("\r", "").Split('\n'))
      if (linha.Trim().Length > 0) return linha.Trim();
    return "";
  }

  /// <summary>Reprovado se algum reprovou; senão Com ressalvas se algum teve ressalva; senão Aprovado se todos aprovaram; senão Pendente.</summary>
  public static ResultadoTeste ResultadoGeral(IEnumerable<ResultadoTeste> resultados)
  {
    var lista = resultados.ToList();
    if (lista.Contains(ResultadoTeste.Reprovado)) return ResultadoTeste.Reprovado;
    if (lista.Contains(ResultadoTeste.ComRessalvas)) return ResultadoTeste.ComRessalvas;
    if (lista.Count > 0 && lista.All(r => r == ResultadoTeste.Aprovado)) return ResultadoTeste.Aprovado;
    return ResultadoTeste.Pendente;
  }
}
