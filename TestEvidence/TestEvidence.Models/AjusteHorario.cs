namespace TestEvidence.Models;

/// <summary>Desloca o horário registrado numa sessão (opção escondida, ver <see cref="ConfiguracaoApp.PermitirAjusteHorario"/>).</summary>
public static class AjusteHorario
{
  /// <summary>Soma o deslocamento (pode ser negativo) à hora de cada print e ao início e ao fim da sessão.
  /// Não mexe em <see cref="DefeitoRegistrado.CriadoEm"/> nem em <see cref="SessaoEvidencia.JiraImportadoEm"/>: registram ações reais.</summary>
  public static void Aplicar(SessaoEvidencia sessao, TimeSpan deslocamento)
  {
    if (deslocamento == TimeSpan.Zero) return;
    foreach (var ev in sessao.Evidencias) ev.CapturadoEm += deslocamento;
    sessao.Inicio += deslocamento;
    if (sessao.Fim.HasValue) sessao.Fim = sessao.Fim.Value + deslocamento;
  }
}
