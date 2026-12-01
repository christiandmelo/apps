using AppsCm.Visual;
using TestEvidence.Models;

namespace TestEvidence.UI;

/// <summary>Escolha dos cenários (sessões da mesma tarefa) e da ordem em que entram no documento consolidado.</summary>
public sealed partial class DocumentoTarefaForm : FormTema
{
  private readonly string? _idEmCaptura;
  private bool _montando;

  /// <summary>Sessões marcadas, na ordem da lista.</summary>
  public IReadOnlyList<SessaoEvidencia> Selecionadas =>
    lstCenarios.Items.Cast<ListViewItem>().Where(i => i.Checked).Select(i => (SessaoEvidencia)i.Tag!).ToList();

  /// <param name="sessoes">Sessões da tarefa, já na ordem inicial (por data de início).</param>
  /// <param name="idEmCaptura">Id da sessão com captura ativa: aparece na lista, mas não pode ser marcada.</param>
  public DocumentoTarefaForm(IReadOnlyList<SessaoEvidencia> sessoes, string? idEmCaptura)
  {
    InitializeComponent();
    _idEmCaptura = idEmCaptura;
    Icon = IconeApp.Obter();

    var tarefa = sessoes.Count > 0 ? sessoes[0].Tarefa : "";
    rotIntro.Text = $"Tarefa {tarefa}: {sessoes.Count} {(sessoes.Count == 1 ? "cenário" : "cenários")}. Marque os que entram no documento e ajuste a ordem.";
    lblAviso.Visible = sessoes.Any(s => s.Id == idEmCaptura);

    _montando = true;
    foreach (var s in sessoes) lstCenarios.Items.Add(CriarItem(s));
    _montando = false;
    if (lstCenarios.Items.Count > 0) lstCenarios.Items[0].Selected = true;
    AtualizarBotoes();
  }

  // o Cenário absorve a largura que sobra; a última coluna é esticada pelo tema
  private void lstCenarios_Resize(object? sender, EventArgs e)
  {
    var outras = 0;
    for (var i = 1; i < lstCenarios.Columns.Count; i++) outras += lstCenarios.Columns[i].Width;
    var livre = lstCenarios.ClientSize.Width - outras;
    if (livre >= 160) lstCenarios.Columns[0].Width = livre;
  }

  private void lstCenarios_ItemCheck(object? sender, ItemCheckEventArgs e)
  {
    // a sessão em captura fica na lista, mas não pode ser marcada
    if (!_montando && e.NewValue == CheckState.Checked && ((SessaoEvidencia)lstCenarios.Items[e.Index].Tag!).Id == _idEmCaptura)
      e.NewValue = CheckState.Unchecked;
  }

  private void lstCenarios_ItemChecked(object? sender, ItemCheckedEventArgs e) => AtualizarBotoes();

  private void lstCenarios_SelectedIndexChanged(object? sender, EventArgs e) => AtualizarBotoes();

  private void btnSubir_Click(object? sender, EventArgs e) => Mover(-1);

  private void btnDescer_Click(object? sender, EventArgs e) => Mover(+1);

  private ListViewItem CriarItem(SessaoEvidencia s)
  {
    var emCaptura = s.Id == _idEmCaptura;
    var cenario = CenariosDaTarefa.PrimeiraLinha(s.Cenario);
    var item = new ListViewItem(cenario.Length > 0 ? cenario : "(sem cenário)")
    {
      Tag = s,
      Checked = !emCaptura,
      UseItemStyleForSubItems = false,
      ForeColor = emCaptura ? Tema.TextoSecundario : Tema.Texto
    };
    var (texto, cor) = emCaptura ? ("Em captura", Tema.TextoSecundario) : s.Resultado switch
    {
      ResultadoTeste.Aprovado => ("Aprovado", Tema.Sucesso),
      ResultadoTeste.Reprovado => ("Reprovado", Tema.Perigo),
      ResultadoTeste.ComRessalvas => ("Com ressalvas", Tema.Alerta),
      _ => ("Pendente", Tema.TextoSecundario)
    };
    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, texto) { ForeColor = cor, Font = Tema.FonteSemibold });
    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, s.Evidencias.Count.ToString()) { ForeColor = item.ForeColor });
    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, s.Inicio.ToString("dd/MM/yyyy HH:mm")) { ForeColor = item.ForeColor });
    return item;
  }

  private void Mover(int delta)
  {
    if (lstCenarios.SelectedItems.Count == 0) return;
    var item = lstCenarios.SelectedItems[0];
    var de = item.Index;
    var para = de + delta;
    if (para < 0 || para >= lstCenarios.Items.Count) return;

    var marcado = item.Checked;
    _montando = true;
    lstCenarios.BeginUpdate();
    lstCenarios.Items.RemoveAt(de);
    lstCenarios.Items.Insert(para, item);
    item.Checked = marcado;
    item.Selected = true;
    item.EnsureVisible();
    lstCenarios.EndUpdate();
    _montando = false;
    AtualizarBotoes();
    lstCenarios.Focus();
  }

  private void AtualizarBotoes()
  {
    if (_montando) return;
    var indice = lstCenarios.SelectedItems.Count > 0 ? lstCenarios.SelectedItems[0].Index : -1;
    btnSubir.Enabled = indice > 0;
    btnDescer.Enabled = indice >= 0 && indice < lstCenarios.Items.Count - 1;
    btnGerar.Enabled = lstCenarios.Items.Cast<ListViewItem>().Any(i => i.Checked);
  }
}
