using System.Text;
using AppsCm.Visual;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Escolha de um caso de teste do Zephyr entre os vinculados à tarefa: lista à esquerda e, à direita,
/// o detalhe (objetivo, pré-condição e passos) do caso selecionado, carregado sob demanda.</summary>
public sealed class EscolherCasoTesteForm : Form
{
  private readonly IReadOnlyList<CasoTesteResumo> _casos;
  private readonly Func<string, CancellationToken, Task<CasoTeste>> _detalhar;
  private readonly Dictionary<string, CasoTeste> _cache = new(StringComparer.OrdinalIgnoreCase);
  private readonly ListView _lista = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false };
  private readonly TextBox _detalhe = new()
  {
    Dock = DockStyle.Fill,
    Multiline = true,
    ReadOnly = true,
    BorderStyle = BorderStyle.None,
    ScrollBars = ScrollBars.Vertical,
    BackColor = Tema.Superficie
  };
  private readonly Button _usar = Tema.BotaoPrimario("Usar este caso");
  private CancellationTokenSource? _cts;
  private bool _confirmando;

  /// <summary>Caso escolhido, já com os passos; null se a QA cancelou.</summary>
  public CasoTeste? CasoEscolhido { get; private set; }

  public EscolherCasoTesteForm(IReadOnlyList<CasoTesteResumo> casos, Func<string, CancellationToken, Task<CasoTeste>> detalhar)
  {
    _casos = casos;
    _detalhar = detalhar;
    Text = "Escolher caso de teste";
    Icon = IconeApp.Obter();
    ClientSize = new Size(940, 540);

    _lista.Columns.Add("Caso", 100);
    _lista.Columns.Add("Nome", 200);
    _lista.Columns.Add("Status", 80);
    Tema.EstilizarLista(_lista);
    foreach (var c in casos)
      _lista.Items.Add(new ListViewItem(new[] { c.Chave, c.Nome, c.Status }) { Tag = c });

    var aviso = Tema.Rotulo($"Esta tarefa tem {casos.Count} casos de teste. Escolha o que será evidenciado.");
    aviso.Dock = DockStyle.Top;
    aviso.AutoSize = false;
    aviso.Height = 28;
    aviso.TextAlign = ContentAlignment.MiddleLeft;

    var cartaoLista = new Cartao { Dock = DockStyle.Fill };
    cartaoLista.Controls.Add(_lista);
    var cartaoDetalhe = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(14, 12, 10, 12) };
    cartaoDetalhe.Controls.Add(_detalhe);
    _detalhe.Font = Tema.Fonte;
    _detalhe.ForeColor = Tema.Texto;

    var grade = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Tema.Fundo };
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16));
    grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
    grade.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
    grade.Controls.Add(cartaoLista, 0, 0);
    grade.Controls.Add(cartaoDetalhe, 2, 0);

    var corpo = new Panel();
    corpo.Controls.Add(grade);
    corpo.Controls.Add(aviso);

    var cancelar = Tema.BotaoSecundario("Cancelar");
    cancelar.DialogResult = DialogResult.Cancel;
    Tema.Dialogo(this, corpo, _usar, cancelar);
    Text = "Escolher caso de teste";

    _usar.Enabled = false;
    _usar.Click += async (_, _) => await ConfirmarAsync();
    _lista.SelectedIndexChanged += async (_, _) => await AoSelecionarAsync();
    _lista.DoubleClick += async (_, _) => await ConfirmarAsync();
    _detalhe.Text = "Selecione um caso para ver o detalhe.";
    FormClosed += (_, _) => { _cts?.Cancel(); _cts?.Dispose(); };
    Shown += (_, _) => { if (_lista.Items.Count > 0) _lista.Items[0].Selected = true; };
  }

  private CasoTesteResumo? Selecionado => _lista.SelectedItems.Count > 0 ? _lista.SelectedItems[0].Tag as CasoTesteResumo : null;

  private async Task AoSelecionarAsync()
  {
    var resumo = Selecionado;
    _usar.Enabled = resumo != null;
    if (resumo == null) return;
    if (_cache.TryGetValue(resumo.Chave, out var pronto))
    {
      _detalhe.Text = Formatar(pronto);
      return;
    }

    _cts?.Cancel();
    _cts = new CancellationTokenSource();
    var ct = _cts.Token;
    _detalhe.Text = $"Carregando {resumo.Chave}…";
    try
    {
      var caso = await _detalhar(resumo.Chave, ct);
      _cache[resumo.Chave] = caso;
      if (!IsDisposed && !ct.IsCancellationRequested && Selecionado?.Chave == resumo.Chave) _detalhe.Text = Formatar(caso);
    }
    catch (OperationCanceledException)
    {
      // a seleção mudou ou o diálogo fechou
    }
    catch (Exception ex)
    {
      if (!IsDisposed && !ct.IsCancellationRequested && Selecionado?.Chave == resumo.Chave)
        _detalhe.Text = ex is JiraException j ? j.Mensagem : "Não foi possível carregar o caso de teste.";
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
        _usar.Enabled = false;
        UseWaitCursor = true;
        try { caso = await _detalhar(resumo.Chave, CancellationToken.None); }
        finally { if (!IsDisposed) { UseWaitCursor = false; _usar.Enabled = true; } }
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
