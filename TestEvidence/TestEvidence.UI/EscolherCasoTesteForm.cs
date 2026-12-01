using System.Text;
using AppsCm.Visual;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Escolha de um caso de teste do Zephyr entre os vinculados à tarefa: lista à esquerda e, à direita,
/// o detalhe (objetivo, pré-condição e passos) do caso selecionado, carregado sob demanda.</summary>
public sealed partial class EscolherCasoTesteForm : FormTema
{
  private readonly IReadOnlyList<CasoTesteResumo> _casos;
  private readonly Func<string, CancellationToken, Task<CasoTeste>> _detalhar;
  private readonly Dictionary<string, CasoTeste> _cache = new(StringComparer.OrdinalIgnoreCase);
  private CancellationTokenSource? _cts;
  private bool _confirmando;

  /// <summary>Caso escolhido, já com os passos; null se a QA cancelou.</summary>
  public CasoTeste? CasoEscolhido { get; private set; }

  public EscolherCasoTesteForm(IReadOnlyList<CasoTesteResumo> casos, Func<string, CancellationToken, Task<CasoTeste>> detalhar)
  {
    InitializeComponent();
    _casos = casos;
    _detalhar = detalhar;
    Icon = IconeApp.Obter();

    foreach (var c in casos)
      lstCasos.Items.Add(new ListViewItem(new[] { c.Chave, c.Nome, c.Status }) { Tag = c });
    rotAviso.Text = $"Esta tarefa tem {casos.Count} casos de teste. Escolha o que será evidenciado.";

    btnUsar.Enabled = false;
    txtDetalhe.Text = "Selecione um caso para ver o detalhe.";
  }

  private async void btnUsar_Click(object? sender, EventArgs e) => await ConfirmarAsync();

  private async void lstCasos_SelectedIndexChanged(object? sender, EventArgs e) => await AoSelecionarAsync();

  private async void lstCasos_DoubleClick(object? sender, EventArgs e) => await ConfirmarAsync();

  private void EscolherCasoTesteForm_FormClosed(object? sender, FormClosedEventArgs e)
  {
    _cts?.Cancel();
    _cts?.Dispose();
  }

  private void EscolherCasoTesteForm_Shown(object? sender, EventArgs e)
  {
    if (lstCasos.Items.Count > 0) lstCasos.Items[0].Selected = true;
  }

  private CasoTesteResumo? Selecionado => lstCasos.SelectedItems.Count > 0 ? lstCasos.SelectedItems[0].Tag as CasoTesteResumo : null;

  private async Task AoSelecionarAsync()
  {
    var resumo = Selecionado;
    btnUsar.Enabled = resumo != null;
    if (resumo == null) return;
    if (_cache.TryGetValue(resumo.Chave, out var pronto))
    {
      txtDetalhe.Text = Formatar(pronto);
      return;
    }

    _cts?.Cancel();
    _cts = new CancellationTokenSource();
    var ct = _cts.Token;
    txtDetalhe.Text = $"Carregando {resumo.Chave}…";
    try
    {
      var caso = await _detalhar(resumo.Chave, ct);
      _cache[resumo.Chave] = caso;
      if (!IsDisposed && !ct.IsCancellationRequested && Selecionado?.Chave == resumo.Chave) txtDetalhe.Text = Formatar(caso);
    }
    catch (OperationCanceledException)
    {
      // a seleção mudou ou o diálogo fechou
    }
    catch (Exception ex)
    {
      if (!IsDisposed && !ct.IsCancellationRequested && Selecionado?.Chave == resumo.Chave)
        txtDetalhe.Text = ex is JiraException j ? j.Mensagem : "Não foi possível carregar o caso de teste.";
    }
  }

  private async Task ConfirmarAsync()
  {
    var resumo = Selecionado;
    if (resumo == null || _confirmando) return;
    _confirmando = true;
    try
    {
      if (!_cache.TryGetValue(resumo.Chave, out var caso))
      {
        btnUsar.Enabled = false;
        UseWaitCursor = true;
        try { caso = await _detalhar(resumo.Chave, CancellationToken.None); }
        finally { if (!IsDisposed) { UseWaitCursor = false; btnUsar.Enabled = true; } }
        _cache[resumo.Chave] = caso;
      }
      if (IsDisposed) return;
      CasoEscolhido = caso;
      DialogResult = DialogResult.OK;
    }
    catch (JiraException ex)
    {
      if (!IsDisposed) MessageBox.Show(this, ex.Mensagem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception)
    {
      if (!IsDisposed) MessageBox.Show(this, "Não foi possível carregar o caso de teste.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
      _confirmando = false;
    }
  }

  /// <summary>Texto do detalhe (também usado nos testes e no harness de prints).</summary>
  internal static string Formatar(CasoTeste caso)
  {
    var sb = new StringBuilder();
    sb.AppendLine($"{caso.Chave} - {caso.Nome}");
    void Bloco(string titulo, string texto)
    {
      if (string.IsNullOrWhiteSpace(texto)) return;
      sb.AppendLine().AppendLine(titulo.ToUpperInvariant()).AppendLine(texto.Replace("\r", "").Replace("\n", Environment.NewLine));
    }
    Bloco("Objetivo", caso.Objetivo);
    Bloco("Pré-condição", caso.PreCondicao);
    if (caso.Passos.Count == 0)
    {
      sb.AppendLine().AppendLine("Este caso não tem passos.");
    }
    else
    {
      sb.AppendLine().AppendLine("PASSOS");
      foreach (var p in caso.Passos.OrderBy(p => p.Ordem))
      {
        sb.AppendLine($"{p.Ordem}. {p.Descricao.Replace("\r", "").Replace("\n", Environment.NewLine + "    ")}");
        if (!string.IsNullOrWhiteSpace(p.DadosTeste))
          sb.AppendLine($"    Dados: {p.DadosTeste.Replace("\r", "").Replace("\n", Environment.NewLine + "    ")}");
        if (!string.IsNullOrWhiteSpace(p.ResultadoEsperado))
          sb.AppendLine($"    Resultado esperado: {p.ResultadoEsperado.Replace("\r", "").Replace("\n", Environment.NewLine + "    ")}");
      }
    }
    return sb.ToString();
  }
}
