using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o DocumentoTarefaForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.</summary>
public sealed class DocumentoTarefaFormDesignerTests
{
  private const string Tela = "DocumentoTarefaForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("crtLista", typeof(Cartao)), ("lstCenarios", typeof(ListaTema)),
    ("flpLaterais", typeof(FlowLayoutPanel)), ("btnSubir", typeof(BotaoSecundario)), ("btnDescer", typeof(BotaoSecundario)),
    ("lblAviso", typeof(Label)), ("rotIntro", typeof(RotuloSecundario)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
    ("btnGerar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  private static SessaoEvidencia Sessao(string id, string cenario, ResultadoTeste r = ResultadoTeste.Aprovado) => new()
  {
    Id = id, Tarefa = "ABC-1", Cenario = cenario, Resultado = r, Inicio = new DateTime(2026, 11, 30, 9, 15, 0)
  };

  private static List<SessaoEvidencia> Sessoes() => new()
  {
    Sessao("a", "Cenário A\nPré-condição"), Sessao("b", "Cenário B", ResultadoTeste.Reprovado), Sessao("c", "Cenário C", ResultadoTeste.ComRessalvas),
  };

  /// <summary>Mostra a tela fora da área visível: a seleção e os eventos da lista só funcionam com a janela criada.</summary>
  private static DocumentoTarefaForm Criar(IReadOnlyList<SessaoEvidencia> sessoes, string? idEmCaptura)
  {
    var form = new DocumentoTarefaForm(sessoes, idEmCaptura);
    form.StartPosition = FormStartPosition.Manual;
    form.Location = new Point(-10000, -10000);
    form.ShowInTaskbar = false;
    form.Show();
    Application.DoEvents();
    return form;
  }

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = Criar(Sessoes(), null);
    DesignerEstilo.Controles(form, Controles);
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    using var form = new DocumentoTarefaForm(Sessoes(), null);
    Assert.Equal("Documento da tarefa", form.Text);
    Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
    Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
    Assert.False(form.MaximizeBox);
    Assert.False(form.MinimizeBox);
    Assert.False(form.ShowInTaskbar);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Same(Campo<Button>(form, "btnGerar"), form.AcceptButton);
    Assert.Same(Campo<Button>(form, "btnCancelar"), form.CancelButton);
    Assert.Equal(DialogResult.OK, Campo<Button>(form, "btnGerar").DialogResult);
    Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnCancelar").DialogResult);
    Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
    var botoes = Campo<FlowLayoutPanel>(form, "flpBotoes");
    Assert.Equal(new[] { "btnGerar", "btnCancelar" }, botoes.Controls.Cast<Control>().Select(c => c.Name));
    Assert.Equal(FlowDirection.RightToLeft, botoes.FlowDirection);
    Assert.Equal(Padding.Empty, Campo<Control>(form, "btnGerar").Margin);
    Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
    Assert.Equal("Tarefa ABC-1: 3 cenários. Marque os que entram no documento e ajuste a ordem.", Campo<Label>(form, "rotIntro").Text);
    Assert.Equal(Tema.Alerta, Campo<Label>(form, "lblAviso").ForeColor);
    Assert.Equal(ContentAlignment.BottomLeft, Campo<Label>(form, "lblAviso").TextAlign);
  }

  [Fact]
  public void Lateral_tem_os_botoes_de_ordem_com_o_tamanho_fixo_original()
  {
    using var form = Criar(Sessoes(), null);
    var laterais = Campo<FlowLayoutPanel>(form, "flpLaterais");
    Assert.Equal(DockStyle.Right, laterais.Dock);
    Assert.Equal(FlowDirection.TopDown, laterais.FlowDirection);
    Assert.False(laterais.WrapContents);
    Assert.Equal(new Padding(12, 0, 0, 0), laterais.Padding);
    Assert.Equal(new[] { "btnSubir", "btnDescer" }, laterais.Controls.Cast<Control>().Select(c => c.Name));
    foreach (var nome in new[] { "btnSubir", "btnDescer" })
    {
      var b = Campo<Button>(form, nome);
      Assert.False(b.AutoSize);
      Assert.Equal(Size.Empty, b.MinimumSize);
      Assert.Equal(new Size(108, 34), b.Size);
      Assert.Equal(new Padding(0, 0, 0, 8), b.Margin);
    }
  }

  [Fact]
  public void Lista_tem_as_colunas_e_propriedades_originais()
  {
    using var form = Criar(Sessoes(), null);
    var lista = Campo<ListView>(form, "lstCenarios");
    Assert.Equal(View.Details, lista.View);
    Assert.True(lista.FullRowSelect);
    Assert.False(lista.MultiSelect);
    Assert.False(lista.HideSelection);
    Assert.True(lista.CheckBoxes);
    Assert.False(lista.GridLines);
    Assert.Equal(DockStyle.Fill, lista.Dock);
    Assert.Equal(new[] { "Cenário", "Resultado", "Prints", "Início" }, lista.Columns.Cast<ColumnHeader>().Select(c => c.Text));
  }

  [Fact]
  public void Ordem_de_tab_segue_a_da_tela_original()
  {
    using var form = Criar(Sessoes(), null);
    Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    Assert.Equal(new[] { "crtLista", "flpLaterais", "lblAviso", "rotIntro" },
      Campo<Control>(form, "pnlConteudo").Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    Assert.Equal(new[] { "btnSubir", "btnDescer" }, Campo<Control>(form, "flpLaterais").Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
  }

  [Fact]
  public void Carrega_os_cenarios_marcados_e_seleciona_o_primeiro()
  {
    using var form = Criar(Sessoes(), null);
    var lista = Campo<ListView>(form, "lstCenarios");
    Assert.Equal(new[] { "Cenário A", "Cenário B", "Cenário C" }, lista.Items.Cast<ListViewItem>().Select(i => i.Text));
    Assert.All(lista.Items.Cast<ListViewItem>(), i => Assert.True(i.Checked));
    Assert.Equal(new[] { "Aprovado", "Reprovado", "Com ressalvas" }, lista.Items.Cast<ListViewItem>().Select(i => i.SubItems[1].Text));
    Assert.Equal(0, lista.SelectedItems[0].Index);
    Assert.Equal(new[] { "a", "b", "c" }, form.Selecionadas.Select(s => s.Id));
    Assert.False(Campo<Button>(form, "btnSubir").Enabled);   // primeiro: não sobe
    Assert.True(Campo<Button>(form, "btnDescer").Enabled);
    Assert.True(Campo<Button>(form, "btnGerar").Enabled);
    Assert.False(Campo<Label>(form, "lblAviso").Visible);
  }

  [Fact]
  public void Sessao_em_captura_aparece_desmarcada_e_nao_pode_ser_marcada()
  {
    using var form = Criar(Sessoes(), "b");
    var lista = Campo<ListView>(form, "lstCenarios");
    Assert.True(Campo<Label>(form, "lblAviso").Visible);
    Assert.False(lista.Items[1].Checked);
    Assert.Equal("Em captura", lista.Items[1].SubItems[1].Text);
    lista.Items[1].Checked = true;   // o ItemCheck desfaz
    Assert.False(lista.Items[1].Checked);
    Assert.Equal(new[] { "a", "c" }, form.Selecionadas.Select(s => s.Id));
  }

  [Fact]
  public void Subir_e_Descer_movem_o_item_selecionado_e_atualizam_os_botoes()
  {
    using var form = Criar(Sessoes(), null);
    var lista = Campo<ListView>(form, "lstCenarios");
    DesignerEstilo.Clicar(Campo<Button>(form, "btnDescer"));
    Assert.Equal(new[] { "b", "a", "c" }, lista.Items.Cast<ListViewItem>().Select(i => ((SessaoEvidencia)i.Tag!).Id));
    Assert.Equal(1, lista.SelectedItems[0].Index);
    Assert.True(Campo<Button>(form, "btnSubir").Enabled);
    DesignerEstilo.Clicar(Campo<Button>(form, "btnDescer"));
    Assert.Equal(new[] { "b", "c", "a" }, lista.Items.Cast<ListViewItem>().Select(i => ((SessaoEvidencia)i.Tag!).Id));
    Assert.False(Campo<Button>(form, "btnDescer").Enabled);   // último: não desce
    DesignerEstilo.Clicar(Campo<Button>(form, "btnSubir"));
    Assert.Equal(new[] { "b", "a", "c" }, lista.Items.Cast<ListViewItem>().Select(i => ((SessaoEvidencia)i.Tag!).Id));
  }

  [Fact]
  public void Gerar_fica_desabilitado_sem_nenhum_cenario_marcado()
  {
    using var form = Criar(Sessoes(), null);
    var lista = Campo<ListView>(form, "lstCenarios");
    foreach (ListViewItem i in lista.Items) i.Checked = false;
    Assert.False(Campo<Button>(form, "btnGerar").Enabled);
    lista.Items[2].Checked = true;
    Assert.True(Campo<Button>(form, "btnGerar").Enabled);
  }

  [Fact]
  public void Singular_na_introducao_com_um_cenario()
  {
    using var form = Criar(new List<SessaoEvidencia> { Sessao("a", "Único") }, null);
    Assert.Contains("1 cenário.", Campo<Label>(form, "rotIntro").Text);
    Assert.False(Campo<Button>(form, "btnSubir").Enabled);
    Assert.False(Campo<Button>(form, "btnDescer").Enabled);
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema() => DesignerEstilo.SemLambdaLacoOuTema(Tela);

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer() => DesignerEstilo.SoComandosConhecidos(Tela);

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components() =>
    DesignerEstilo.DeclaraCamposNoFimEDispose(Tela, Controles.Select(c => c.Nome).Concat(new[] { "colCenario", "colResultado", "colPrints", "colInicio" }));
}
