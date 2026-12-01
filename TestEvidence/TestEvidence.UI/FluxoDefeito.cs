using AppsCm.Compartilhado;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Entrada comum para registrar um defeito (Revisão e lista): checagens, aviso de duplicidade e abertura do DefeitoForm.</summary>
internal static class FluxoDefeito
{
  private const string Titulo = "Registrar defeito";

  /// <summary>Habilitado se a sessão tem a tarefa do Jira e o Jira está configurado no apps-cm.</summary>
  public static bool Pode(SessaoEvidencia sessao) =>
    !string.IsNullOrWhiteSpace(sessao.JiraChave) && ConexaoJira.Carregar().Configurada;

  public static void Abrir(IWin32Window dono, SessaoEvidencia sessao, SessaoRepository repo, ConfiguracaoApp config)
  {
    if (string.IsNullOrWhiteSpace(sessao.JiraChave))
    {
      MessageBox.Show(dono, "Esta evidência não está ligada a uma tarefa do Jira. Importe a tarefa para registrar o defeito.",
        Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }

    JiraClient jira;
    try
    {
      jira = JiraClient.De(ConexaoJira.Carregar());
    }
    catch (JiraException ex)
    {
      MessageBox.Show(dono, ex.Mensagem, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }

    // defeito já criado com anexos que não subiram: oferece completar em vez de criar outro
    var comPendentes = sessao.Defeitos.LastOrDefault(d => d.ArquivosPendentes.Count > 0);
    if (comPendentes != null &&
        MessageBox.Show(dono,
          $"O defeito {comPendentes.Chave} foi criado, mas {comPendentes.ArquivosPendentes.Count} anexo(s) não foram enviados.\nReenviar agora?",
          Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
    {
      using var reenvio = new DefeitoForm(sessao, repo, config, jira, comPendentes);
      reenvio.ShowDialog(dono);
      return;
    }

    if (sessao.Defeitos.Count > 0)
    {
      var chaves = string.Join(", ", sessao.Defeitos.Select(d => d.Chave));
      var texto = sessao.Defeitos.Count == 1
        ? $"Esta evidência já tem o defeito {chaves}. Criar outro?"
        : $"Esta evidência já tem os defeitos {chaves}. Criar outro?";
      if (MessageBox.Show(dono, texto, Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        return;
    }

    using var form = new DefeitoForm(sessao, repo, config, jira);
    form.ShowDialog(dono);
  }
}
