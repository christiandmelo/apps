using AppsCm.Visual;
using TestEvidence.Models;

namespace TestEvidence.UI;

/// <summary>Escolha dos cenários (sessões da mesma tarefa) e da ordem em que entram no documento consolidado.</summary>
public sealed class DocumentoTarefaForm : Form
{
  private readonly ListView _lista = new()
  {
    Dock = DockStyle.Fill,
    View = View.Details,
    FullRowSelect = true,
    MultiSelect = false,
    HideSelection = false,
    CheckBoxes = true
  };
  private readonly Button _btnSubir = Tema.BotaoSecundario("Subir");
  private readonly Button _btnDescer = Tema.BotaoSecundario("Descer");
  private readonly Button _btnGerar = Tema.BotaoPrimario("Gerar documento");
  private readonly string? _idEmCaptura;
  private bool _montando;

  /// <summary>Sessões marcadas, na ordem da lista.</summary>
  public IReadOnlyList<SessaoEvidencia> Selecionadas =>
    _lista.Items.Cast<ListViewItem>().Where(i => i.Checked).Select(i => (SessaoEvidencia)i.Tag!).ToList();

  /// <param name="sessoes">Sessões da tarefa, já na ordem inicial (por data de início).</param>
  /// <param name="idEmCaptura">Id da sessão com captura ativa: aparece na lista, mas não pode ser marcada.</param>
  public DocumentoTarefaForm(IReadOnlyList<SessaoEvidencia> sessoes, string? idEmCaptura)
  {
    _idEmCaptura = idEmCaptura;
    Text = "Documento da tarefa";
    Icon = IconeApp.Obter();
    ClientSize = new Size(900, 500);

    var tarefa = sessoes.Count > 0 ? sessoes[0].Tarefa : "";
    var intro = new Label
    {
      Text = $"Tarefa {tarefa}: {sessoes.Count} {(sessoes.Count == 1 ? "cenário" : "cenários")}. Marque os que entram no documento e ajuste a ordem.",
      Dock = DockStyle.Top,
      Height = 32,
      ForeColor = Tema.TextoSecundario
    };

    _lista.Columns.Add("Cenário", 400);
    _lista.Columns.Add("Resultado", 165);
    _lista.Columns.Add("Prints", 90);
    _lista.Columns.Add("Início", 170);
    _lista.GridLines = false;
    Tema.EstilizarLista(_lista);
    // o Cenário absorve a largura que sobra; a última coluna é esticada pelo tema
    _lista.Resize += (_, _) =>
    {
      var outras = 0;
      for (var i = 1; i < _lista.Columns.Count; i++) outras += _lista.Columns[i].Width;
      var livre = _lista.ClientSize.Width - outras;
      if (livre >= 160) _lista.Columns[0].Width = livre;
    };

    var cartao = new Cartao { Dock = DockStyle.Fill };
    cartao.Controls.Add(_lista);

    var laterais = new FlowLayoutPanel
    {
      Dock = DockStyle.Right,
      Width = 128,
      FlowDirection = FlowDirection.TopDown,
      WrapContents = false,
      Padding = new Padding(12, 0, 0, 0)
    };
    foreach (var b in new[] { _btnSubir, _btnDescer })
    {
      b.AutoSize = false;
      b.MinimumSize = Size.Empty;
      b.Size = new Size(108, 34);
      b.Margin = new Padding(0, 0, 0, 8);
    }
    laterais.Controls.AddRange(new Control[] { _btnSubir, _btnDescer });

    var aviso = new Label
    {
      Text = "O cenário em captura não pode ser incluído: pause ou finalize a captura antes.",
      Dock = DockStyle.Bottom,
      Height = 28,
      TextAlign = ContentAlignment.BottomLeft,
      ForeColor = Tema.Alerta,
      Visible = sessoes.Any(s => s.Id == idEmCaptura)
    };

    var corpo = new Panel();
    corpo.Controls.Add(cartao);
    corpo.Controls.Add(laterais);
    corpo.Controls.Add(aviso);
    corpo.Controls.Add(intro);

    var cancelar = Tema.BotaoSecundario("Cancelar");
    cancelar.DialogResult = DialogResult.Cancel;
    _btnGerar.DialogResult = DialogResult.OK;
    Tema.Dialogo(this, corpo, _btnGerar, cancelar);

    _montando = true;
    foreach (var s in sessoes) _lista.Items.Add(CriarItem(s));
    _montando = false;
    if (_lista.Items.Count > 0) _lista.Items[0].Selected = true;

    _lista.ItemCheck += (_, e) =>
    {
      // a sessão em captura fica na lista, mas não pode ser marcada
      if (!_montando && e.NewValue == CheckState.Checked && ((SessaoEvidencia)_lista.Items[e.Index].Tag!).Id == _idEmCaptura)
        e.NewValue = CheckState.Unchecked;
    };
    _lista.ItemChecked += (_, _) => AtualizarBotoes();
    _lista.SelectedIndexChanged += (_, _) => AtualizarBotoes();
    _btnSubir.Click += (_, _) => Mover(-1);
    _btnDescer.Click += (_, _) => Mover(+1);
    AtualizarBotoes();
  }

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
    if (_lista.SelectedItems.Count == 0) return;
    var item = _lista.SelectedItems[0];
    var de = item.Index;
    var para = de + delta;
    if (para < 0 || para >= _lista.Items.Count) return;

    var marcado = item.Checked;
    _montando = true;
    _lista.BeginUpdate();
    _lista.Items.RemoveAt(de);
    _lista.Items.Insert(para, item);
    item.Checked = marcado;
    item.Selected = true;
    item.EnsureVisible();
    _lista.EndUpdate();
    _montando = false;
    AtualizarBotoes();
    _lista.Focus();
  }

  private void AtualizarBotoes()
  {
    if (_montando) return;
    var indice = _lista.SelectedItems.Count > 0 ? _lista.SelectedItems[0].Index : -1;
    _btnSubir.Enabled = indice > 0;
    _btnDescer.Enabled = indice >= 0 && indice < _lista.Items.Count - 1;
    _btnGerar.Enabled = _lista.Items.Cast<ListViewItem>().Any(i => i.Checked);
  }
}
