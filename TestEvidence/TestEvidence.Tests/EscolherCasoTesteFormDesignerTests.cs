using AppsCm.Visual;
using TestEvidence.Services.Jira;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o EscolherCasoTesteForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.</summary>
public sealed class EscolherCasoTesteFormDesignerTests
{
  private const string Tela = "EscolherCasoTesteForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("tblGrade", typeof(TableLayoutPanel)),
    ("crtLista", typeof(Cartao)), ("lstCasos", typeof(ListaTema)), ("crtDetalhe", typeof(Cartao)), ("txtDetalhe", typeof(TextBox)),
    ("rotAviso", typeof(Rotulo)), ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
    ("btnUsar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  private static readonly List<CasoTesteResumo> Casos = new()
  {
    new("ABC-T1", "Primeiro caso", "Approved"),
    new("ABC-T2", "Segundo caso", "Draft"),
  };

  private static EscolherCasoTesteForm Criar(Func<string, CancellationToken, Task<CasoTeste>>? detalhar = null) =>
    new(Casos, detalhar ?? ((_, _) => throw new InvalidOperationException("não deveria buscar")));

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = Criar();
    DesignerEstilo.Controles(form, Controles);
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    using var form = Criar();
    Assert.Equal("Escolher caso de teste", form.Text);
    Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
    Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
    Assert.False(form.MaximizeBox);
    Assert.False(form.MinimizeBox);
    Assert.False(form.ShowInTaskbar);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Same(DesignerEstilo.Campo(form, "btnUsar"), form.AcceptButton);
    Assert.Same(DesignerEstilo.Campo(form, "btnCancelar"), form.CancelButton);
    Assert.Equal(DialogResult.Cancel, ((Button)DesignerEstilo.Campo(form, "btnCancelar")!).DialogResult);
    Assert.True(((FaixaComBorda)DesignerEstilo.Campo(form, "pnlRodape")!).BordaEmCima);
    var botoes = (FlowLayoutPanel)DesignerEstilo.Campo(form, "flpBotoes")!;
    Assert.Equal(new[] { "btnUsar", "btnCancelar" }, botoes.Controls.Cast<Control>().Select(c => c.Name));
    Assert.Equal(FlowDirection.RightToLeft, botoes.FlowDirection);
    Assert.Equal(Padding.Empty, ((Control)DesignerEstilo.Campo(form, "btnUsar")!).Margin);
    Assert.Equal(new Padding(20, 16, 20, 16), ((Control)DesignerEstilo.Campo(form, "pnlCorpo")!).Padding);
    Assert.Equal(new Padding(14, 12, 10, 12), ((Control)DesignerEstilo.Campo(form, "crtDetalhe")!).Padding);
    // o botão só habilita ao selecionar um caso
    Assert.False(((Button)DesignerEstilo.Campo(form, "btnUsar")!).Enabled);
    Assert.Equal("Esta tarefa tem 2 casos de teste. Escolha o que será evidenciado.", ((Label)DesignerEstilo.Campo(form, "rotAviso")!).Text);
    Assert.Equal("Selecione um caso para ver o detalhe.", ((TextBox)DesignerEstilo.Campo(form, "txtDetalhe")!).Text);
  }

  [Fact]
  public void Lista_e_detalhe_tem_as_colunas_e_propriedades_originais()
  {
    using var form = Criar();
    var lista = (ListView)DesignerEstilo.Campo(form, "lstCasos")!;
    Assert.Equal(View.Details, lista.View);
    Assert.True(lista.FullRowSelect);
    Assert.False(lista.MultiSelect);
    Assert.False(lista.HideSelection);
    Assert.Equal(DockStyle.Fill, lista.Dock);
    Assert.Equal(new[] { "Caso", "Nome", "Status" }, lista.Columns.Cast<ColumnHeader>().Select(c => c.Text));
    Assert.Equal(new[] { "ABC-T1", "ABC-T2" }, lista.Items.Cast<ListViewItem>().Select(i => i.Text));
    Assert.All(lista.Items.Cast<ListViewItem>(), i => Assert.IsType<CasoTesteResumo>(i.Tag));
    var detalhe = (TextBox)DesignerEstilo.Campo(form, "txtDetalhe")!;
    Assert.True(detalhe.Multiline);
    Assert.True(detalhe.ReadOnly);
    Assert.Equal(BorderStyle.None, detalhe.BorderStyle);
    Assert.Equal(ScrollBars.Vertical, detalhe.ScrollBars);
    Assert.Equal(Tema.Superficie, detalhe.BackColor);
    Assert.Equal(Tema.Fonte, detalhe.Font);
    Assert.Equal(Tema.Texto, detalhe.ForeColor);
  }

  [Fact]
  public void Grade_tem_duas_colunas_iguais_e_um_vao_de_16()
  {
    using var form = Criar();
    var grade = (TableLayoutPanel)DesignerEstilo.Campo(form, "tblGrade")!;
    Assert.Equal(3, grade.ColumnCount);
    Assert.Equal(1, grade.RowCount);
    Assert.Equal(new[] { 50F, 16F, 50F }, grade.ColumnStyles.Cast<ColumnStyle>().Select(c => c.Width));
    Assert.Equal(new[] { SizeType.Percent, SizeType.Absolute, SizeType.Percent }, grade.ColumnStyles.Cast<ColumnStyle>().Select(c => c.SizeType));
    Assert.Equal(grade.GetControlFromPosition(0, 0), DesignerEstilo.Campo(form, "crtLista"));
    Assert.Equal(grade.GetControlFromPosition(2, 0), DesignerEstilo.Campo(form, "crtDetalhe"));
    var aviso = (Label)DesignerEstilo.Campo(form, "rotAviso")!;
    Assert.False(aviso.AutoSize);
    Assert.Equal(DockStyle.Top, aviso.Dock);
    Assert.Equal(ContentAlignment.MiddleLeft, aviso.TextAlign);
  }

  [Fact]
  public void Ordem_de_tab_segue_a_da_tela_original()
  {
    using var form = Criar();
    Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    var conteudo = (Control)DesignerEstilo.Campo(form, "pnlConteudo")!;
    Assert.Equal(new[] { "tblGrade", "rotAviso" }, conteudo.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    var grade = (Control)DesignerEstilo.Campo(form, "tblGrade")!;
    Assert.Equal(new[] { "crtLista", "crtDetalhe" }, grade.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema() => DesignerEstilo.SemLambdaLacoOuTema(Tela);

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer() => DesignerEstilo.SoComandosConhecidos(Tela);

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components() =>
    DesignerEstilo.DeclaraCamposNoFimEDispose(Tela, Controles.Select(c => c.Nome).Concat(new[] { "colCaso", "colNome", "colStatus" }));
}
