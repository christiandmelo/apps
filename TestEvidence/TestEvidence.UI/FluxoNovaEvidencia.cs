using TestEvidence.Models;
using TestEvidence.Services;

namespace TestEvidence.UI;

/// <summary>Fluxo de criar uma evidência a partir do diálogo (nova, ou novo cenário de uma tarefa) e iniciar a captura.</summary>
internal static class FluxoNovaEvidencia
{
  private const string Titulo = "Evidência de Teste";

  /// <summary>Abre a NovaSessaoForm (preenchida com o modelo, se houver), cria a sessão e inicia a captura (ou só salva, pelo botão Salvar). Devolve o controlador, ou null se não iniciou.</summary>
  public static ControladorSessao? Executar(IWin32Window dono, ConfiguracaoApp config, SessaoRepository repo, Form? shell, SessaoEvidencia? modelo = null)
  {
    if (ControladorSessao.Ativo != null)
    {
      MessageBox.Show(dono, "Já existe uma evidência em andamento. Finalize ou pause antes de iniciar outra.", Titulo,
        MessageBoxButtons.OK, MessageBoxIcon.Information);
      return null;
    }

    using var form = new NovaSessaoForm(config, modelo);
    if (form.ShowDialog(dono) != DialogResult.OK) return null;
    try
    {
      var sessao = repo.Criar(form.Dados);
      if (form.IniciarCaptura) return ControladorSessao.Iniciar(sessao, config, repo, shell);

      // Salvar: a evidência fica criada e pausada, pronta para o "Evidenciar" da lista
      sessao.Status = StatusSessao.Pausada;
      repo.Salvar(sessao);
      ControladorSessao.NotificarEstado();
      return null;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(dono, $"Não foi possível criar a sessão: {ex.Message}", Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return null;
    }
  }
}
