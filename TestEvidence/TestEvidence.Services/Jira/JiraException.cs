namespace TestEvidence.Services.Jira;

public enum TipoErroJira { Credencial, NaoEncontrado, Indisponivel, Validacao, RespostaInvalida }

/// <summary>Falha ao falar com o Jira. A mensagem é amigável para a UI; o detalhe traz o corpo do erro
/// (sem headers e sem o token).</summary>
public sealed class JiraException : Exception
{
  public JiraException(TipoErroJira tipo, string mensagem, string? detalhe = null, Exception? interna = null)
    : base(mensagem, interna)
  {
    Tipo = tipo;
    Detalhe = detalhe ?? "";
  }

  public TipoErroJira Tipo { get; }

  public string Mensagem => Message;

  public string Detalhe { get; }

  /// <summary>Status HTTP da resposta (0 quando o erro não veio de uma resposta, como falha de rede ou validação local).</summary>
  public int Status { get; init; }

  /// <summary>Erros por campo de um 400 (ex.: criação de issue sem campo obrigatório). Vazio nos demais casos.</summary>
  public ErrosJira Erros { get; init; } = ErrosJira.Vazio;
}
