using AppsCm.Visual;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o LegendaForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.</summary>
public sealed class LegendaFormDesignerTests
{
  private const string Tela = "LegendaForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlDireita", typeof(Panel)), ("txtLegenda", typeof(CampoTexto)), ("rotDica", typeof(RotuloSecundario)),
    ("pnlBotoes", typeof(Panel)), ("btnSalvar", typeof(BotaoPrimario)), ("btnDescartar", typeof(BotaoPerigo)),
    ("cboEtapa", typeof(CampoCombo)), ("picMiniatura", typeof(PictureBox)),
  };

  private static LegendaForm Criar(string etapaAtual = "Execução") =>
    new(new Bitmap(800, 500), new[] { "Antes", "Execução", "Resultado" }, etapaAtual);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = Criar();
    DesignerEstilo.Controles(form, Controles);
  }

  [Fact]
  public void Janela_e_layout_mantem_o_comportamento_original()
  {
    using var form = Criar();
    Assert.Equal("Legenda da evidência", form.Text);
    Assert.Equal(FormBorderStyle.FixedToolWindow, form.FormBorderStyle);
    Assert.Equal(FormStartPosition.Manual, form.StartPosition);
    Assert.True(form.TopMost);
    Assert.False(form.ShowInTaskbar);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Null(form.AcceptButton);   // Enter é tratado no KeyDown do campo de legenda
    Assert.Null(form.CancelButton);

    var txt = (TextBox)DesignerEstilo.Campo(form, "txtLegenda")!;
    Assert.True(txt.Multiline);
    Assert.False(txt.AcceptsReturn);
    Assert.Equal(ScrollBars.Vertical, txt.ScrollBars);
    Assert.Equal(DockStyle.Fill, txt.Dock);
    var cbo = (ComboBox)DesignerEstilo.Campo(form, "cboEtapa")!;
    Assert.Equal(ComboBoxStyle.DropDownList, cbo.DropDownStyle);
    Assert.Equal(DockStyle.Top, cbo.Dock);
    Assert.Equal(DockStyle.Left, ((Control)DesignerEstilo.Campo(form, "picMiniatura")!).Dock);
    Assert.Equal(DockStyle.Left, ((Control)DesignerEstilo.Campo(form, "btnDescartar")!).Dock);
    Assert.Equal(DockStyle.Right, ((Control)DesignerEstilo.Campo(form, "btnSalvar")!).Dock);
    Assert.Equal(Padding.Empty, ((Control)DesignerEstilo.Campo(form, "btnSalvar")!).Margin);
    Assert.Equal(34, ((Control)DesignerEstilo.Campo(form, "pnlBotoes")!).Height);
    var dica = (Label)DesignerEstilo.Campo(form, "rotDica")!;
    Assert.Equal(8.5f, dica.Font.Size);
    Assert.Equal(Tema.TextoSecundario, dica.ForeColor);
    Assert.Equal("Enter salva • Shift+Enter quebra linha • Esc salva sem legenda", dica.Text);
  }

  [Fact]
  public void Ordem_de_tab_segue_a_da_tela_original()
  {
    using var form = Criar();
    var direita = (Control)DesignerEstilo.Campo(form, "pnlDireita")!;
    Assert.Equal(new[] { "txtLegenda", "rotDica", "pnlBotoes", "cboEtapa" }, direita.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    var botoes = (Control)DesignerEstilo.Campo(form, "pnlBotoes")!;
    Assert.Equal(new[] { "btnSalvar", "btnDescartar" }, botoes.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
  }

  [Fact]
  public void Carrega_as_etapas_e_a_miniatura()
  {
    using var form = Criar("Resultado");
    var cbo = (ComboBox)DesignerEstilo.Campo(form, "cboEtapa")!;
    Assert.Equal(3, cbo.Items.Count);
    Assert.Equal("Resultado", form.Etapa);
    Assert.NotNull(((PictureBox)DesignerEstilo.Campo(form, "picMiniatura")!).Image);
    Assert.False(form.Descartado);
  }

  [Fact]
  public void Etapa_desconhecida_cai_na_primeira()
  {
    using var form = Criar("Outra");
    Assert.Equal("Antes", form.Etapa);
  }

  [Fact]
  public void Descartar_marca_descartado_e_cancela_e_Salvar_confirma()
  {
    using var form = Criar();
    DesignerEstilo.Clicar((Button)DesignerEstilo.Campo(form, "btnDescartar")!);
    Assert.True(form.Descartado);
    Assert.Equal(DialogResult.Cancel, form.DialogResult);

    using var outro = Criar();
    ((TextBox)DesignerEstilo.Campo(outro, "txtLegenda")!).Text = "  uma legenda ";
    DesignerEstilo.Clicar((Button)DesignerEstilo.Campo(outro, "btnSalvar")!);
    Assert.False(outro.Descartado);
    Assert.Equal(DialogResult.OK, outro.DialogResult);
    Assert.Equal("uma legenda", outro.Legenda);
  }

  // ---------- o .Designer.cs só tem o que o serializador do Visual Studio entende ----------

  [Fact]
  public void InitializeComponent_nao_tem_lambda_laco_ou_tema() => DesignerEstilo.SemLambdaLacoOuTema(Tela);

  [Fact]
  public void InitializeComponent_so_tem_atribuicoes_e_chamadas_conhecidas_do_Designer() => DesignerEstilo.SoComandosConhecidos(Tela);

  [Fact]
  public void Designer_declara_os_campos_no_fim_e_o_Dispose_com_components() =>
    DesignerEstilo.DeclaraCamposNoFimEDispose(Tela, Controles.Select(c => c.Nome));
}
