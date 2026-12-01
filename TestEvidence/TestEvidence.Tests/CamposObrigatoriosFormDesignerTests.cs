using AppsCm.Visual;
using TestEvidence.Services.Jira;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que a moldura do CamposObrigatoriosForm (partial class + .Designer.cs) está no Designer e que os campos dinâmicos
/// continuam sendo montados em código, na mesma ordem e com o mesmo comportamento.</summary>
public sealed class CamposObrigatoriosFormDesignerTests
{
  private const string Tela = "CamposObrigatoriosForm";

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("flpCampos", typeof(FlowLayoutPanel)), ("rotIntro", typeof(Rotulo)), ("chkLembrar", typeof(CheckBox)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)), ("btnCriar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private static CampoPedido Pedido(string id, string nome, string tipo, string custom = "", IReadOnlyList<OpcaoCampo>? opcoes = null, bool suportado = true) =>
    new(id, nome, "campo obrigatório", suportado ? new CampoMeta(id, nome, true, tipo, tipo == "array" ? "option" : "", custom, opcoes ?? Array.Empty<OpcaoCampo>(), null) : null);

  private static readonly OpcaoCampo[] Opcoes = { new("1", "Alta"), new("2", "Baixa") };

  private static CamposObrigatoriosForm Criar(params CampoPedido[] pedidos) => new("ABC", pedidos);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var form = Criar(Pedido("customfield_1", "Texto", "string"));
      DesignerEstilo.Controles(form, Controles);
    });
  }

  [Fact]
  public void Dialogo_de_campos_mantem_o_comportamento_original()
  {
    Sta.Executar(() =>
    {
      using var form = Criar(Pedido("customfield_1", "Texto", "string"));
      Assert.False(form.SomenteAviso);
      Assert.Equal("Campos obrigatórios do Jira", form.Text);
      Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
      Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
      Assert.False(form.MaximizeBox);
      Assert.False(form.MinimizeBox);
      Assert.False(form.ShowInTaskbar);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(620, 560)), form.ClientSize);
      Assert.Same(Campo<Button>(form, "btnCriar"), form.AcceptButton);
      Assert.Same(Campo<Button>(form, "btnCancelar"), form.CancelButton);
      Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnCancelar").DialogResult);
      Assert.Equal("Cancelar", Campo<Button>(form, "btnCancelar").Text);
      Assert.Equal("Criar defeito", Campo<Button>(form, "btnCriar").Text);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnCriar").Margin);
      Assert.Equal(FlowDirection.RightToLeft, Campo<FlowLayoutPanel>(form, "flpBotoes").FlowDirection);
      Assert.Equal(new[] { "btnCriar", "btnCancelar" }, Campo<Control>(form, "flpBotoes").Controls.Cast<Control>().Select(c => c.Name));
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
      var fluxo = Campo<FlowLayoutPanel>(form, "flpCampos");
      Assert.Equal(FlowDirection.TopDown, fluxo.FlowDirection);
      Assert.False(fluxo.WrapContents);
      Assert.True(fluxo.AutoScroll);
      Assert.Equal(DockStyle.Fill, fluxo.Dock);
      Assert.Contains("projeto ABC", Campo<Control>(form, "rotIntro").Text);
      Assert.Equal("Lembrar estes valores para o projeto ABC", Campo<CheckBox>(form, "chkLembrar").Text);
      Assert.True(form.Lembrar);
      Assert.Equal(new Padding(0, 0, 0, 8), Campo<Control>(form, "rotIntro").Margin);
      Assert.Equal(new Padding(0, 8, 0, 0), Campo<Control>(form, "chkLembrar").Margin);
    });
  }

  [Fact]
  public void Campos_dinamicos_ficam_entre_a_introducao_e_o_lembrar_na_ordem_dos_pedidos()
  {
    Sta.Executar(() =>
    {
      using var form = Criar(
        Pedido("a", "Número", "number"),
        Pedido("b", "Opção", "option", opcoes: Opcoes),
        Pedido("c", "Lista", "array", opcoes: Opcoes),
        Pedido("d", "Cascata", "option-with-child", opcoes: Opcoes),
        Pedido("e", "Texto longo", "string", custom: "com.atlassian.jira.plugin.system.customfieldtypes:textarea"));
      var filhos = Campo<FlowLayoutPanel>(form, "flpCampos").Controls.Cast<Control>().ToList();
      Assert.Same(Campo<Control>(form, "rotIntro"), filhos[0]);
      Assert.Same(Campo<Control>(form, "chkLembrar"), filhos[^1]);
      // para cada pedido: rótulo do campo + mensagem do Jira + controle
      var rotulos = filhos.OfType<Rotulo>().Where(r => r.Font.Name == "Segoe UI Semibold").Select(r => r.Text).ToList();
      Assert.Equal(new[] { "Número", "Opção", "Lista", "Cascata", "Texto longo" }, rotulos);
      Assert.Single(filhos.OfType<NumericUpDown>());
      Assert.Single(filhos.OfType<ComboBox>());   // o da opção; pai e filho da cascata ficam lado a lado num painel
      Assert.Equal(2, filhos.OfType<FlowLayoutPanel>().Single().Controls.OfType<ComboBox>().Count());
      Assert.Single(filhos.OfType<CheckedListBox>());
      var texto = filhos.OfType<TextBox>().Single();
      Assert.True(texto.Multiline);
      Assert.Equal(form.LogicalToDeviceUnits(540), texto.Width);
      Assert.Equal(DockStyle.None, texto.Dock);
    });
  }

  [Fact]
  public void Campo_nao_suportado_mostra_so_o_aviso()
  {
    Sta.Executar(() =>
    {
      using var form = Criar(Pedido("x", "Parente", "issuelink", suportado: false));
      Assert.True(form.SomenteAviso);
      Assert.Equal("Campo obrigatório não suportado", form.Text);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(620, 340)), form.ClientSize);
      Assert.Equal("Não foi possível criar o defeito.", Campo<Control>(form, "rotIntro").Text);
      Assert.Equal("Fechar", Campo<Control>(form, "btnCancelar").Text);
      Assert.False(Campo<Control>(form, "btnCriar").Visible);
      Assert.Same(Campo<Button>(form, "btnCancelar"), form.AcceptButton);
      var filhos = Campo<FlowLayoutPanel>(form, "flpCampos").Controls.Cast<Control>().ToList();
      Assert.DoesNotContain(Campo<Control>(form, "chkLembrar"), filhos);
      Assert.Contains(filhos, c => c.Text.Contains("'Parente'"));
      Assert.Contains(filhos, c => c.Text.StartsWith("Jira: "));
    });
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
