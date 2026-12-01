using System.Diagnostics;
using AppsCm.Compartilhado;
using TestEvidence.Models;
using TestEvidence.Services;

namespace TestEvidence.UI;

/// <summary>Fluxo de gerar o .docx (escolha do destino, geração, marcar como finalizada), compartilhado por Revisão e histórico.</summary>
internal static class GeradorDocumento
{
  private const string Titulo = "Evidência de Teste";

  public static bool Gerar(IWin32Window dono, SessaoEvidencia sessao, SessaoRepository repo, ConfiguracaoApp config)
  {
    if (sessao.Evidencias.Count == 0 &&
        MessageBox.Show(dono, "A sessão não tem evidências. Gerar o documento mesmo assim?", Titulo,
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return false;

    var arquivo = EscolherDestino(dono, sessao, config, "");
    if (arquivo == null) return false;
    if (!Escrever(dono, () => new DocumentoWordService().Gerar(sessao, repo.PastaDa(sessao), arquivo))) return false;

    sessao.Status = StatusSessao.Finalizada;
    sessao.Fim = DateTime.Now;
    sessao.UltimoDocumentoGerado = arquivo;
    ControladorSessao.SalvarSeguro(repo, sessao);
    ControladorSessao.NotificarEstado();

    PerguntarEAbrir(dono, arquivo);
    return true;
  }

  /// <summary>
  /// Um único .docx com os cenários (sessões da mesma tarefa) na ordem recebida. Não altera as sessões:
  /// o consolidado é uma visão delas, então status, fim e último documento de cada uma ficam como estão.
  /// </summary>
  public static bool GerarConsolidado(IWin32Window dono, IReadOnlyList<SessaoEvidencia> sessoes, SessaoRepository repo, ConfiguracaoApp config)
  {
    if (sessoes.Count == 0) return false;
    if (sessoes.All(s => s.Evidencias.Count == 0) &&
        MessageBox.Show(dono, "Os cenários escolhidos não têm evidências. Gerar o documento mesmo assim?", Titulo,
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return false;

    var arquivo = EscolherDestino(dono, sessoes[0], config, " - consolidado");
    if (arquivo == null) return false;
    var cenarios = sessoes.Select(s => new CenarioDocumento(s, repo.PastaDa(s))).ToList();
    if (!Escrever(dono, () => new DocumentoWordService().GerarConsolidado(cenarios, arquivo))) return false;

    PerguntarEAbrir(dono, arquivo);
    return true;
  }

  /// <summary>Pasta dos documentos da configuração (ou Documentos, se não der para criá-la) e nome padrão com o cliente; null se cancelou.</summary>
  private static string? EscolherDestino(IWin32Window dono, SessaoEvidencia sessao, ConfiguracaoApp config, string sufixoNome)
  {
    var pasta = config.PastaSaidaEfetiva;
    try { Directory.CreateDirectory(pasta); }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { pasta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); }

    static string Sanitizar(string texto) => string.Concat(texto.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
    var nomeTarefa = Sanitizar(sessao.Tarefa);
    var nomeCliente = Sanitizar(VinculoCatalogo.Nomes(sessao, CatalogoClientes.Carregar()).cliente);
    using var dlg = new SaveFileDialog
    {
      Filter = "Documento Word (*.docx)|*.docx",
      InitialDirectory = pasta,
      FileName = nomeCliente.Length > 0
        ? $"Evidencia_{nomeCliente}_{nomeTarefa}_{DateTime.Now:yyyyMMdd}{sufixoNome}.docx"
        : $"Evidencia_{nomeTarefa}_{DateTime.Now:yyyyMMdd}{sufixoNome}.docx"
    };
    return dlg.ShowDialog(dono) == DialogResult.OK ? dlg.FileName : null;
  }

  /// <summary>Executa a gravação com cursor de espera; falha de I/O vira mensagem (nunca derruba o app).</summary>
  private static bool Escrever(IWin32Window dono, Action gravar)
  {
    var cursorAnterior = Cursor.Current;
    try
    {
      Cursor.Current = Cursors.WaitCursor;
      gravar();
      return true;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(dono, ex.Message, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return false;
    }
    finally
    {
      Cursor.Current = cursorAnterior;
    }
  }

  private static void PerguntarEAbrir(IWin32Window dono, string arquivo)
  {
    if (MessageBox.Show(dono, "Documento gerado. Abrir o documento?", Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
    try { Process.Start(new ProcessStartInfo(arquivo) { UseShellExecute = true }); }
    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException) { }
  }
}
