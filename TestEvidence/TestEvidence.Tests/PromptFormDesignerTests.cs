using AppsCm.Visual;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o PromptForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original.</summary>
public sealed class PromptFormDesignerTests
{
  private const string Tela = "PromptForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("txtValor", typeof(CampoTexto)), ("rotMensagem", typeof(Rotulo)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
    ("btnOk", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    using var form = new PromptForm("Título", "Mensagem");
    DesignerEstilo.Controles(form, Controles);
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    using var form = new PromptForm("Título", "Mensagem", "inicial");
    Assert.Equal("Título", form.Text);
    Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
    Assert.Equal(FormStartPosition.CenterScreen, form.StartPosition);
    Assert.False(form.MaximizeBox);
    Assert.False(form.MinimizeBox);
    Assert.False(form.ShowInTaskbar);
    Assert.True(form.TopMost);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Same(DesignerEstilo.Campo(form, "btnOk"), form.AcceptButton);
    Assert.Same(DesignerEstilo.Campo(form, "btnCancelar"), form.CancelButton);
    Assert.Equal(DialogResult.OK, ((Button)DesignerEstilo.Campo(form, "btnOk")!).DialogResult);
    Assert.Equal(DialogResult.Cancel, ((Button)DesignerEstilo.Campo(form, "btnCancelar")!).DialogResult);
    Assert.True(((FaixaComBorda)DesignerEstilo.Campo(form, "pnlRodape")!).BordaEmCima);
    var botoes = (FlowLayoutPanel)DesignerEstilo.Campo(form, "flpBotoes")!;
    Assert.Equal(new[] { "btnOk", "btnCancelar" }, botoes.Controls.Cast<Control>().Select(c => c.Name));
    Assert.Equal(FlowDirection.RightToLeft, botoes.FlowDirection);
    Assert.Equal(Padding.Empty, ((Control)DesignerEstilo.Campo(form, "btnOk")!).Margin);
    Assert.Equal(new Padding(20, 16, 20, 16), ((Control)DesignerEstilo.Campo(form, "pnlCorpo")!).Padding);
    Assert.Equal(DockStyle.Top, ((Control)DesignerEstilo.Campo(form, "txtValor")!).Dock);
    Assert.Equal(DockStyle.Top, ((Control)DesignerEstilo.Campo(form, "rotMensagem")!).Dock);
  }

  [Fact]
  public void Ordem_de_tab_segue_a_da_tela_original()
  {
    using var form = new PromptForm("Título", "Mensagem");
    var conteudo = (Control)DesignerEstilo.Campo(form, "pnlConteudo")!;
    Assert.Equal(new[] { "txtValor", "rotMensagem" }, conteudo.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
    Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
  }

  [Fact]
  public void Mostra_a_mensagem_e_o_valor_inicial_e_devolve_o_valor_sem_espacos()
  {
    using var form = new PromptForm("Título", "Chave do projeto:", "  ABC ");
    Assert.Equal("Chave do projeto:", ((Label)DesignerEstilo.Campo(form, "rotMensagem")!).Text);
    Assert.Equal("  ABC ", ((TextBox)DesignerEstilo.Campo(form, "txtValor")!).Text);
    Assert.Equal("ABC", form.Valor);
    using var vazio = new PromptForm("Título", "Mensagem");
    Assert.Equal("", vazio.Valor);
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
