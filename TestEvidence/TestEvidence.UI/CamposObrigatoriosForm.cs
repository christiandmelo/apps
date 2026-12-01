using System.Globalization;
using System.Text.Json.Nodes;
using AppsCm.Visual;
using TestEvidence.Services.Jira;

namespace TestEvidence.UI;

/// <summary>Campo que o Jira exigiu: id e mensagem vindos do erro 400; Meta é null se o campo não apareceu no createmeta.</summary>
public sealed record CampoPedido(string Id, string Nome, string MensagemJira, CampoMeta? Meta)
{
  public bool Suportado => Meta != null && ConversorCampo.Suporta(Meta);
}

/// <summary>
/// Pergunta à QA só os campos que o Jira recusou, com um controle por tipo de campo. Se algum campo não for de um tipo suportado,
/// a tela só explica (não há nova tentativa). O resultado em Valores é o trecho de "fields" a enviar.
/// </summary>
public sealed class CamposObrigatoriosForm : Form
{
  private sealed record Linha(CampoPedido Pedido, Func<ValorCampo> Ler, Func<bool> Preenchido);

  private const int LarguraControle = 540;

  private readonly List<Linha> _linhas = new();
  private readonly CheckBox _chkLembrar;

  /// <summary>True quando a tela só informa que há campo não suportado (sem botão de confirmar).</summary>
  public bool SomenteAviso { get; }

  public JsonObject Valores { get; private set; } = new();

  public bool Lembrar => _chkLembrar.Checked;

  private readonly IReadOnlyDictionary<string, string> _sugestoes;

  /// <param name="sugestoes">Nome do campo → valor sugerido (PadroesTestEvidence.SugestoesDefeito: arquivo de padrões + configs.json); só pré-preenche.</param>
  public CamposObrigatoriosForm(string projeto, IReadOnlyList<CampoPedido> campos, IReadOnlyDictionary<string, string>? sugestoes = null)
  {
    _sugestoes = sugestoes ?? new Dictionary<string, string>();
    SomenteAviso = campos.Any(c => !c.Suportado);
    Text = SomenteAviso ? "Campo obrigatório não suportado" : "Campos obrigatórios do Jira";
    Icon = IconeApp.Obter();
    ClientSize = new Size(620, SomenteAviso ? 340 : 560);

    var fluxo = new FlowLayoutPanel
    {
      Dock = DockStyle.Fill,
      FlowDirection = FlowDirection.TopDown,
      WrapContents = false,
      AutoScroll = true,
      Padding = Padding.Empty
    };

    var intro = Tema.Rotulo(SomenteAviso
      ? "Não foi possível criar o defeito."
      : $"O Jira exige estes campos para criar o defeito no projeto {projeto}. Confira ou informe os valores (só estes serão perguntados).");
    intro.MaximumSize = new Size(LarguraControle, 0);
    intro.Margin = new Padding(0, 0, 0, 8);
    fluxo.Controls.Add(intro);

    _chkLembrar = new CheckBox
    {
      Text = $"Lembrar estes valores para o projeto {projeto}",
      AutoSize = true,
      Checked = true,
      Margin = new Padding(0, 8, 0, 0)
    };

    var principal = Tema.BotaoPrimario("Criar defeito");
    var cancelar = Tema.BotaoSecundario(SomenteAviso ? "Fechar" : "Cancelar");
    cancelar.DialogResult = DialogResult.Cancel;

    if (SomenteAviso)
    {
      foreach (var c in campos.Where(c => !c.Suportado))
      {
        var l = Tema.Rotulo(
          $"O Jira exige o campo '{c.Nome}', que o TestEvidence ainda não sabe preencher. " +
          "Crie o defeito manualmente ou peça a inclusão desse tipo de campo.");
        l.MaximumSize = new Size(LarguraControle, 0);
        l.Margin = new Padding(0, 0, 0, 2);
        fluxo.Controls.Add(l);
        if (c.MensagemJira.Length > 0)
        {
          var m = Tema.RotuloSecundario($"Jira: {c.MensagemJira}");
          m.MaximumSize = new Size(LarguraControle, 0);
          m.Margin = new Padding(0, 0, 0, 12);
          fluxo.Controls.Add(m);
        }
      }
      principal.Visible = false;
    }
    else
    {
      foreach (var c in campos) AdicionarCampo(fluxo, c);
      fluxo.Controls.Add(_chkLembrar);
      principal.Click += (_, _) => Confirmar();
    }

    Tema.Dialogo(this, fluxo, principal, cancelar);
    if (SomenteAviso) AcceptButton = cancelar;
    ActiveControl = fluxo.Controls.OfType<Control>().FirstOrDefault(c => c is TextBox or ComboBox or CheckedListBox or NumericUpDown);
  }

  // ---------- um controle por tipo ----------

  private void AdicionarCampo(FlowLayoutPanel fluxo, CampoPedido pedido)
  {
    var meta = pedido.Meta!;
    var rotulo = Tema.Rotulo(meta.Nome);
    rotulo.Font = Tema.FonteSemibold;
    rotulo.Margin = new Padding(0, 6, 0, 2);
    fluxo.Controls.Add(rotulo);
    if (pedido.MensagemJira.Length > 0)
    {
      var msg = Tema.RotuloSecundario(pedido.MensagemJira);
      msg.MaximumSize = new Size(LarguraControle, 0);
      msg.Margin = new Padding(0, 0, 0, 2);
      fluxo.Controls.Add(msg);
    }

    switch (meta.Tipo.ToLowerInvariant())
    {
      case "number":
      {
        var n = new NumericUpDown { Width = 200, DecimalPlaces = 0, Minimum = -1_000_000_000, Maximum = 1_000_000_000, Margin = new Padding(0, 0, 0, 8) };
        Tema.EstilizarCampo(n);
        fluxo.Controls.Add(n);
        _linhas.Add(new Linha(pedido, () => ValorCampo.DeTexto(n.Value.ToString(CultureInfo.InvariantCulture)), () => true));
        break;
      }
      case "date":
      case "datetime":
      {
        var dt = meta.Tipo.Equals("datetime", StringComparison.OrdinalIgnoreCase);
        var d = new DateTimePicker
        {
          Width = 220,
          Format = dt ? DateTimePickerFormat.Custom : DateTimePickerFormat.Short,
          CustomFormat = "dd/MM/yyyy HH:mm",
          Margin = new Padding(0, 0, 0, 8)
        };
        fluxo.Controls.Add(d);
        _linhas.Add(new Linha(pedido, () => ValorCampo.DeData(new DateTimeOffset(dt ? d.Value : d.Value.Date)), () => true));
        break;
      }
      case "option":
      case "priority":
      {
        var combo = Combo(meta.ValoresPermitidos);
        Selecionar(combo, meta.Padrao?.Id);
        if (combo.SelectedItem == null) SelecionarTexto(combo, Sugestao(meta)?.Pai);
        fluxo.Controls.Add(combo);
        _linhas.Add(new Linha(pedido, () => ValorCampo.DeOpcao((combo.SelectedItem as OpcaoCampo)?.Id), () => combo.SelectedItem != null));
        break;
      }
      case "option-with-child":
      {
        var pai = Combo(meta.ValoresPermitidos);
        pai.Width = LarguraControle / 2 - 6;
        pai.Margin = new Padding(0, 0, 0, 4);
        var filho = Combo(Array.Empty<OpcaoCampo>());
        filho.Width = LarguraControle / 2 - 6;
        filho.Margin = new Padding(0, 0, 0, 8);
        pai.SelectedIndexChanged += (_, _) =>
        {
          filho.Items.Clear();
          if (pai.SelectedItem is OpcaoCampo o) filho.Items.AddRange(o.Filhos.Cast<object>().ToArray());
          filho.Enabled = filho.Items.Count > 0;
        };
        Selecionar(pai, meta.Padrao?.Id);
        if (pai.SelectedItem == null && Sugestao(meta) is { } sugestao)
        {
          SelecionarTexto(pai, sugestao.Pai);   // carrega os filhos pelo SelectedIndexChanged
          SelecionarTexto(filho, sugestao.Filho);
        }
        if (pai.SelectedItem == null) filho.Enabled = false;
        // pai e filho lado a lado
        var linha = new FlowLayoutPanel { Width = LarguraControle, Height = 42, WrapContents = false, Margin = new Padding(0, 0, 0, 4), Padding = Padding.Empty };
        pai.Margin = new Padding(0, 0, 8, 0);
        filho.Margin = Padding.Empty;
        linha.Controls.Add(pai);
        linha.Controls.Add(filho);
        fluxo.Controls.Add(linha);
        _linhas.Add(new Linha(pedido,
          () => ValorCampo.DeCascata((pai.SelectedItem as OpcaoCampo)?.Id, (filho.SelectedItem as OpcaoCampo)?.Id),
          () => pai.SelectedItem is OpcaoCampo o && (o.Filhos.Count == 0 || filho.SelectedItem != null)));
        break;
      }
      case "array":
      {
        var lista = new CheckedListBox
        {
          Width = LarguraControle,
          Height = Math.Clamp(meta.ValoresPermitidos.Count * 20 + 6, 60, 130),
          CheckOnClick = true,
          IntegralHeight = false,
          Margin = new Padding(0, 0, 0, 8)
        };
        Tema.EstilizarCampo(lista);
        foreach (var o in meta.ValoresPermitidos) lista.Items.Add(o, o.Id == meta.Padrao?.Id);
        fluxo.Controls.Add(lista);
        _linhas.Add(new Linha(pedido,
          () => ValorCampo.DeOpcoes(lista.CheckedItems.Cast<OpcaoCampo>().Select(o => o.Id)),
          () => lista.CheckedItems.Count > 0));
        break;
      }
      default: // string, user
      {
        var multi = meta.Tipo.Equals("string", StringComparison.OrdinalIgnoreCase) && meta.MultiLinha;
        var t = new TextBox
        {
          Width = LarguraControle,
          Multiline = multi,
          Height = multi ? 70 : 28,
          ScrollBars = multi ? ScrollBars.Vertical : ScrollBars.None,
          AcceptsReturn = multi,
          Margin = new Padding(0, 0, 0, 8)
        };
        Tema.EstilizarCampo(t);
        if (meta.Tipo.Equals("user", StringComparison.OrdinalIgnoreCase)) t.PlaceholderText = "login do usuário no Jira";
        else if (Sugestao(meta) is { } sugestao) t.Text = sugestao.Texto;
        fluxo.Controls.Add(t);
        _linhas.Add(new Linha(pedido, () => ValorCampo.DeTexto(t.Text), () => t.Text.Trim().Length > 0));
        break;
      }
    }
  }

  private static ComboBox Combo(IReadOnlyList<OpcaoCampo> opcoes)
  {
    var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = LarguraControle, Margin = new Padding(0, 0, 0, 8) };
    Tema.EstilizarCampo(c);
    c.Items.AddRange(opcoes.Cast<object>().ToArray());
    return c;
  }

  private sealed record ValorSugerido(string Texto, string Pai, string? Filho);

  /// <summary>Sugestão configurada para o campo (pelo nome, sem diferenciar maiúsculas nem acentos); "Pai > Filho" nas cascatas.</summary>
  private ValorSugerido? Sugestao(CampoMeta meta)
  {
    var valor = _sugestoes.FirstOrDefault(kv => TextoIgual(kv.Key, meta.Nome)).Value;
    if (string.IsNullOrWhiteSpace(valor)) return null;
    var partes = valor.Split(new[] { '>', '›' }, 2, StringSplitOptions.TrimEntries);
    return new ValorSugerido(valor.Trim(), partes[0], partes.Length > 1 ? partes[1] : null);
  }

  private static bool TextoIgual(string? a, string? b) =>
    string.Compare(a?.Trim(), b?.Trim(), CultureInfo.CurrentCulture, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;

  /// <summary>Marca a opção pelo texto (sugestão); se não existir entre as opções do Jira, deixa sem seleção.</summary>
  private static void SelecionarTexto(ComboBox combo, string? texto)
  {
    if (string.IsNullOrWhiteSpace(texto)) return;
    var achada = combo.Items.Cast<OpcaoCampo>().FirstOrDefault(o => TextoIgual(o.Texto, texto));
    if (achada != null) combo.SelectedItem = achada;
  }

  /// <summary>Marca a opção pelo id (valor padrão do Jira); sem padrão ou sem a opção, deixa sem seleção.</summary>
  private static void Selecionar(ComboBox combo, string? id)
  {
    if (id == null) return;
    var achada = combo.Items.Cast<OpcaoCampo>().FirstOrDefault(o => o.Id == id);
    if (achada != null) combo.SelectedItem = achada;
  }

  private void Confirmar()
  {
    foreach (var linha in _linhas)
    {
      if (linha.Preenchido()) continue;
      MessageBox.Show(this, $"Preencha o campo \"{linha.Pedido.Meta!.Nome}\".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }

    var valores = new JsonObject();
    foreach (var linha in _linhas)
      if (ConversorCampo.Converter(linha.Pedido.Meta!, linha.Ler()) is { } json)
        valores[linha.Pedido.Meta!.Id] = json;
    Valores = valores;
    DialogResult = DialogResult.OK;
  }
}
