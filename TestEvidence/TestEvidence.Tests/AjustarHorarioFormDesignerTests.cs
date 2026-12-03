using AppsCm.Visual;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o AjustarHorarioForm (partial class + .Designer.cs) monta os controles esperados, calcula a prévia e só habilita Aplicar com deslocamento.</summary>
public sealed class AjustarHorarioFormDesignerTests
{
  private const string Tela = "AjustarHorarioForm";
  private static readonly DateTime Primeiro = new(2026, 12, 1, 8, 0, 0);

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("rotInstrucao", typeof(Rotulo)), ("flpCampos", typeof(FlowLayoutPanel)),
    ("rotHoras", typeof(Rotulo)), ("numHoras", typeof(NumericUpDown)), ("rotMinutos", typeof(Rotulo)), ("numMinutos", typeof(NumericUpDown)),
    ("rotPrevia", typeof(Rotulo)), ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
    ("btnAplicar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = new AjustarHorarioForm(Primeiro);
    DesignerEstilo.Controles(form, Controles);
  }

  [Fact]
  public void Dialogo_tem_Aplicar_e_Cancelar_como_Accept_e_Cancel()
  {
    using var form = new AjustarHorarioForm(Primeiro);
    Assert.Equal("Ajustar horário", form.Text);
    Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.False(form.MaximizeBox);
    Assert.False(form.MinimizeBox);
    Assert.False(form.ShowInTaskbar);
    Assert.Same(Campo<Button>(form, "btnAplicar"), form.AcceptButton);
    Assert.Same(Campo<Button>(form, "btnCancelar"), form.CancelButton);
    Assert.Equal(DialogResult.OK, Campo<Button>(form, "btnAplicar").DialogResult);
    Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnCancelar").DialogResult);
    Assert.Equal(new[] { "btnAplicar", "btnCancelar" }, Campo<FlowLayoutPanel>(form, "flpBotoes").Controls.Cast<Control>().Select(c => c.Name));
  }

  [Fact]
  public void Campos_tem_os_limites_pedidos()
  {
    using var form = new AjustarHorarioForm(Primeiro);
    var horas = Campo<NumericUpDown>(form, "numHoras");
    var minutos = Campo<NumericUpDown>(form, "numMinutos");
    Assert.Equal((-48m, 48m), (horas.Minimum, horas.Maximum));
    Assert.Equal((-59m, 59m), (minutos.Minimum, minutos.Maximum));
    Assert.Equal(new[] { "rotHoras", "numHoras", "rotMinutos", "numMinutos" },
      Campo<FlowLayoutPanel>(form, "flpCampos").Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
  }

  [Fact]
  public void Aplicar_comeca_desabilitado_e_so_habilita_com_deslocamento()
  {
    using var form = new AjustarHorarioForm(Primeiro);
    var aplicar = Campo<Button>(form, "btnAplicar");
    Assert.False(aplicar.Enabled);
    Assert.Equal(TimeSpan.Zero, form.Deslocamento);
    Campo<NumericUpDown>(form, "numMinutos").Value = -15;
    Assert.True(aplicar.Enabled);
    Campo<NumericUpDown>(form, "numMinutos").Value = 0;
    Assert.False(aplicar.Enabled);
  }

  [Fact]
  public void Previa_mostra_o_primeiro_print_antes_e_depois_e_o_deslocamento_sai_em_TimeSpan()
  {
    using var form = new AjustarHorarioForm(Primeiro);
    Assert.Contains("01/12 08:00", Campo<Label>(form, "rotPrevia").Text);
    Campo<NumericUpDown>(form, "numHoras").Value = 3;
    Assert.Equal("Primeiro print: 01/12 08:00 → 01/12 11:00", Campo<Label>(form, "rotPrevia").Text);
    Assert.Equal(TimeSpan.FromHours(3), form.Deslocamento);
    Campo<NumericUpDown>(form, "numHoras").Value = -1;
    Campo<NumericUpDown>(form, "numMinutos").Value = -30;
    Assert.Equal("Primeiro print: 01/12 08:00 → 01/12 06:30", Campo<Label>(form, "rotPrevia").Text);
    Assert.Equal(new TimeSpan(-1, -30, 0), form.Deslocamento);
  }

  [Fact]
  public void Sem_prints_a_previa_avisa_e_o_aviso_vale_para_todos_os_prints()
  {
    using var form = new AjustarHorarioForm(null);
    Assert.Equal("Esta evidência não tem prints.", Campo<Label>(form, "rotPrevia").Text);
    Assert.Contains("todos os prints", Campo<Label>(form, "rotInstrucao").Text);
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
