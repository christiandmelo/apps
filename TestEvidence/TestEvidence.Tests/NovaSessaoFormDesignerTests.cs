using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o NovaSessaoForm (partial class + .Designer.cs) monta os controles esperados, usa o CabecalhoSessaoPanel
/// e mantém o comportamento original. Usa pasta temporária, nunca os dados reais; nunca clica em Iniciar (gravaria a configuração).</summary>
[Collection("CatalogoCompartilhado")]
public sealed class NovaSessaoFormDesignerTests : IDisposable
{
  private const string Tela = "NovaSessaoForm";
  private readonly PastaCompartilhadaTemporaria _pasta = new();

  public void Dispose() => _pasta.Dispose();

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("pnlConteudo", typeof(Panel)), ("cabecalho", typeof(CabecalhoSessaoPanel)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)),
    ("btnIniciar", typeof(BotaoPrimario)), ("btnCancelar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var form = new NovaSessaoForm(new ConfiguracaoApp());
      DesignerEstilo.Controles(form, Controles);
    });
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    Sta.Executar(() =>
    {
      using var form = new NovaSessaoForm(new ConfiguracaoApp());
      Assert.Equal("Nova evidência", form.Text);
      Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
      Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
      Assert.False(form.MaximizeBox);
      Assert.False(form.MinimizeBox);
      Assert.False(form.ShowInTaskbar);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Null(form.AcceptButton);   // os campos multilinha do cabeçalho usam Enter
      Assert.Same(Campo<Button>(form, "btnCancelar"), form.CancelButton);
      Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnCancelar").DialogResult);
      Assert.Equal(DialogResult.None, Campo<Button>(form, "btnIniciar").DialogResult);   // só fecha com OK depois de validar a tarefa
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      var botoes = Campo<FlowLayoutPanel>(form, "flpBotoes");
      Assert.Equal(new[] { "btnIniciar", "btnCancelar" }, botoes.Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(FlowDirection.RightToLeft, botoes.FlowDirection);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnIniciar").Margin);
      Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
      Assert.Equal("Iniciar", Campo<Button>(form, "btnIniciar").Text);
      Assert.Equal("Cancelar", Campo<Button>(form, "btnCancelar").Text);
    });
  }

  [Fact]
  public void Cabecalho_fica_no_topo_com_etapas_e_a_ordem_de_tab_e_a_original()
  {
    Sta.Executar(() =>
    {
      using var form = new NovaSessaoForm(new ConfiguracaoApp());
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.Equal(DockStyle.Top, cabecalho.Dock);
      Assert.True(cabecalho.ComEtapas);
      Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
      Assert.Equal(new[] { "cabecalho" }, Campo<Control>(form, "pnlConteudo").Controls.Cast<Control>().Select(c => c.Name));
    });
  }

  [Fact]
  public void Nova_evidencia_parte_dos_padroes_da_configuracao()
  {
    Sta.Executar(() =>
    {
      var config = new ConfiguracaoApp { UltimoTestador = "Maria QA", UltimoAmbiente = "Produção", AmbientesUsados = new List<string> { "Produção", "Homologação" } };
      using var form = new NovaSessaoForm(config);
      Assert.Equal("Maria QA", form.Dados.Testador);
      Assert.Equal("Produção", form.Dados.Ambiente);
      Assert.Equal(new[] { "Antes", "Execução", "Resultado" }, form.Dados.Etapas);
      Assert.Equal("Antes", form.Dados.EtapaAtual);
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.Equal("Maria QA", Campo<TextBox>(cabecalho, "txtTestador").Text);
      Assert.Equal("Produção", Campo<ComboBox>(cabecalho, "cboAmbiente").Text);
      Assert.Equal(new[] { "Produção", "Homologação" }, Campo<ComboBox>(cabecalho, "cboAmbiente").Items.Cast<string>());
      Assert.Equal(string.Join(Environment.NewLine, config.EtapasPadrao), Campo<TextBox>(cabecalho, "txtEtapas").Text);
      Assert.Equal("", cabecalho.Tarefa);
      Assert.Equal(config.Jira.UsarPassosComoEtapas, cabecalho.UsarPassosComoEtapas);
    });
  }

  [Fact]
  public void Sem_ultimo_testador_usa_o_usuario_do_windows()
  {
    Sta.Executar(() =>
    {
      using var form = new NovaSessaoForm(new ConfiguracaoApp());
      Assert.Equal(Environment.UserName, form.Dados.Testador);
    });
  }

  [Fact]
  public void Novo_cenario_parte_do_modelo_da_tarefa()
  {
    Sta.Executar(() =>
    {
      var origem = new SessaoEvidencia
      {
        Id = "o", Tarefa = "ABC-1", Titulo = "Título", Requisito = "Requisito", Cenario = "Cenário antigo", Ambiente = "Homologação",
        Etapas = new List<string> { "Passo 1", "Resultado" }, JiraChave = "ABC-1",
      };
      var modelo = CenariosDaTarefa.NovoCenarioDe(origem);
      using var form = new NovaSessaoForm(new ConfiguracaoApp { UltimoTestador = "Maria QA" }, modelo);
      Assert.Equal("Novo cenário", form.Text);
      Assert.Same(modelo, form.Dados);
      Assert.Equal("Maria QA", form.Dados.Testador);
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.Equal("ABC-1", cabecalho.Tarefa);
      Assert.Equal("ABC-1", cabecalho.JiraChave);
      Assert.Equal("Título", Campo<TextBox>(cabecalho, "txtTitulo").Text);
      Assert.Equal("", Campo<TextBox>(cabecalho, "txtCenario").Text);   // só o cenário fica para a QA digitar
      Assert.Equal("Passo 1" + Environment.NewLine + "Resultado", Campo<TextBox>(cabecalho, "txtEtapas").Text);
    });
  }

  [Fact]
  public void Altura_da_janela_se_ajusta_ao_cabecalho_mais_o_corpo_e_o_rodape()
  {
    Sta.Executar(() =>
    {
      using var form = new NovaSessaoForm(new ConfiguracaoApp());
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      var corpo = Campo<Control>(form, "pnlCorpo");
      var rodape = Campo<Control>(form, "pnlRodape");
      var esperada = cabecalho.GetPreferredSize(new Size(Campo<Control>(form, "pnlConteudo").Width, 0)).Height + corpo.Padding.Vertical + rodape.Height;
      Assert.Equal(esperada, form.ClientSize.Height);
      // em 96 DPI: 448 (cabeçalho) + 32 (padding do corpo) + 62 (rodapé), como no cálculo original
      Assert.Equal(form.LogicalToDeviceUnits(448 + 32 + 62), form.ClientSize.Height);
      Assert.Equal(form.LogicalToDeviceUnits(640), form.ClientSize.Width);
    });
  }

  [Fact]
  public void Com_a_tela_visivel_os_controles_do_cabecalho_ficam_dentro_da_area_do_corpo()
  {
    Sta.Executar(() =>
    {
      using var form = JanelaDeTeste.MostrarForaDaTela(new NovaSessaoForm(new ConfiguracaoApp()));
      var corpo = Campo<Control>(form, "pnlConteudo");
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.True(cabecalho.Bottom <= corpo.ClientSize.Height, $"cabeçalho corta: {cabecalho.Bottom} > {corpo.ClientSize.Height}");
      Assert.Equal(corpo.ClientSize.Width, cabecalho.Width);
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
