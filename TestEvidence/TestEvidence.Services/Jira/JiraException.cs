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
}
