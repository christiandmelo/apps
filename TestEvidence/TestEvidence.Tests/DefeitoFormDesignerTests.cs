using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.Services.Jira;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o DefeitoForm (partial class + .Designer.cs) monta os controles esperados e mantém o comportamento original
/// (miniaturas, pré-marcação, contador, modo de reenvio). Usa pasta temporária e uma conexão do Jira de mentira: nada é enviado.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class DefeitoFormDesignerTests : IDisposable
{
  private const string Tela = "DefeitoForm";
  private readonly PastaCompartilhadaTemporaria _pasta = new();
  private readonly string _raiz = Path.Combine(Path.GetTempPath(), "te-defeito-" + Guid.NewGuid().ToString("N"));

  public void Dispose()
  {
    _pasta.Dispose();
    try { Directory.Delete(_raiz, recursive: true); } catch (IOException) { }
  }

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlCorpo", typeof(Panel)), ("tblCorpo", typeof(TableLayoutPanel)),
    ("pnlCabResumo", typeof(Panel)), ("rotResumo", typeof(Rotulo)), ("lblContador", typeof(RotuloSecundario)),
    ("pnlResumo", typeof(Panel)), ("txtResumo", typeof(CampoTexto)),
    ("pnlCabDescricao", typeof(Panel)), ("rotDescricao", typeof(Rotulo)), ("flpRestaurar", typeof(FlowLayoutPanel)), ("btnRestaurar", typeof(BotaoSecundario)),
    ("pnlDescricao", typeof(Panel)), ("txtDescricao", typeof(CampoTexto)),
    ("pnlCabPrints", typeof(Panel)), ("rotPrints", typeof(Rotulo)), ("flpMarcar", typeof(FlowLayoutPanel)), ("btnMarcar", typeof(BotaoSecundario)), ("btnDesmarcar", typeof(BotaoSecundario)),
    ("pnlPrints", typeof(Panel)), ("lstPrints", typeof(ListView)),
    ("pnlDocx", typeof(Panel)), ("chkDocx", typeof(CheckBox)),
    ("pnlStatus", typeof(Panel)), ("txtFalhas", typeof(CampoTexto)), ("flpResultado", typeof(FlowLayoutPanel)),
    ("lnkDefeito", typeof(LinkLabel)), ("btnCopiar", typeof(BotaoSecundario)), ("btnReenviar", typeof(BotaoPrimario)), ("lblStatus", typeof(RotuloSecundario)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoes", typeof(FlowLayoutPanel)), ("btnCriar", typeof(BotaoPrimario)), ("btnFechar", typeof(BotaoSecundario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private DefeitoForm Criar(DefeitoRegistrado? reenviar = null)
  {
    var repo = new SessaoRepository(Path.Combine(_raiz, "sessoes"));
    var sessao = new SessaoEvidencia
    {
      Id = "def1", Tarefa = "ABC-1", Titulo = "Título", Cliente = "AeC", Projeto = "Fin", Ambiente = "Homologação", Testador = "Maria QA",
      Cenario = "ABC-T1 - Cenário", JiraChave = "ABC-1", Resultado = ResultadoTeste.Reprovado, Etapas = new() { "Passo 1", "Resultado" },
    };
    var pastaImg = Path.Combine(_raiz, "sessoes", sessao.Id, "img");
    Directory.CreateDirectory(pastaImg);
    for (var i = 1; i <= 3; i++)
    {
      using var bmp = new Bitmap(320, 180);
      var arq = Path.Combine("img", $"{i:000}.png");
      bmp.Save(Path.Combine(_raiz, "sessoes", sessao.Id, arq));
      sessao.Evidencias.Add(new Evidencia { Ordem = i, Etapa = i == 3 ? "Resultado" : "Passo 1", ArquivoImagem = arq, Legenda = $"Legenda {i}" });
    }
    PastaCompartilhadaTemporaria.ConfigurarJiraDeMentira();
    var jira = JiraClient.De(AppsCm.Compartilhado.ConexaoJira.Carregar());
    return new DefeitoForm(sessao, repo, new ConfiguracaoApp(), jira, reenviar);
  }

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      using var form = Criar();
      DesignerEstilo.Controles(form, Controles);
    });
  }

  [Fact]
  public void Dialogo_mantem_o_comportamento_original()
  {
    Sta.Executar(() =>
    {
      using var form = Criar();
      Assert.Equal("Registrar defeito — ABC-1", form.Text);
      Assert.Equal(FormBorderStyle.FixedDialog, form.FormBorderStyle);
      Assert.Equal(FormStartPosition.CenterParent, form.StartPosition);
      Assert.False(form.MaximizeBox);
      Assert.False(form.MinimizeBox);
      Assert.False(form.ShowInTaskbar);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Null(form.AcceptButton);   // Enter nos campos de texto não pode criar o defeito
      Assert.Same(Campo<Button>(form, "btnFechar"), form.CancelButton);
      Assert.Equal(DialogResult.Cancel, Campo<Button>(form, "btnFechar").DialogResult);   // o CancelButton do form define isso (já era assim com Tema.Dialogo)
      Assert.Equal(DialogResult.None, Campo<Button>(form, "btnCriar").DialogResult);
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      Assert.Equal(FlowDirection.RightToLeft, Campo<FlowLayoutPanel>(form, "flpBotoes").FlowDirection);
      Assert.Equal(new[] { "btnCriar", "btnFechar" }, Campo<Control>(form, "flpBotoes").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new Padding(20, 16, 20, 16), Campo<Control>(form, "pnlCorpo").Padding);
      Assert.Equal(new Padding(20, 14, 20, 0), Campo<Control>(form, "pnlRodape").Padding);
      Assert.Equal(new[] { "pnlCorpo", "pnlRodape" }, form.Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(form.LogicalToDeviceUnits(new Size(900, 640)), form.ClientSize);   // cabe em 1080p a 150% (antes 840)
    });
  }

  [Fact]
  public void Grade_tem_as_oito_linhas_originais()
  {
    Sta.Executar(() =>
    {
      using var form = Criar();
      var grade = Campo<TableLayoutPanel>(form, "tblCorpo");
      Assert.Equal(1, grade.ColumnCount);
      Assert.Equal(8, grade.RowCount);
      Assert.Equal(new[] { (SizeType.Absolute, 28f), (SizeType.Absolute, 38f), (SizeType.Absolute, 40f), (SizeType.Percent, 100f), (SizeType.Absolute, 40f), (SizeType.Absolute, 140f), (SizeType.Absolute, 36f), (SizeType.Absolute, 110f) },
        grade.RowStyles.Cast<RowStyle>().Select(r => (r.SizeType, r.Height)));
      Assert.Equal(new[] { "pnlCabResumo", "pnlResumo", "pnlCabDescricao", "pnlDescricao", "pnlCabPrints", "pnlPrints", "pnlDocx", "pnlStatus" },
        Enumerable.Range(0, 8).Select(l => grade.GetControlFromPosition(0, l)!.Name));
      foreach (Control c in grade.Controls) { Assert.Equal(DockStyle.Fill, c.Dock); Assert.Equal(Padding.Empty, c.Margin); }
      Assert.Equal(new[] { "rotResumo", "lblContador" }, Campo<Control>(form, "pnlCabResumo").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(DockStyle.Right, Campo<Control>(form, "lblContador").Dock);
      Assert.Equal(DockStyle.Right, Campo<Control>(form, "flpRestaurar").Dock);
      Assert.Equal(DockStyle.Right, Campo<Control>(form, "flpMarcar").Dock);
      Assert.Equal(new[] { "btnMarcar", "btnDesmarcar" }, Campo<Control>(form, "flpMarcar").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new Padding(0, 0, 8, 0), Campo<Control>(form, "btnMarcar").Margin);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnDesmarcar").Margin);
      Assert.Equal(new[] { "txtFalhas", "flpResultado", "lblStatus" }, Campo<Control>(form, "pnlStatus").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new[] { "lnkDefeito", "btnCopiar", "btnReenviar" }, Campo<Control>(form, "flpResultado").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new Padding(0, 4, 8, 0), Campo<Control>(form, "btnCopiar").Margin);
      Assert.Equal(new Padding(0, 4, 0, 0), Campo<Control>(form, "btnReenviar").Margin);
      Assert.Equal(new Padding(0, 8, 14, 0), Campo<Control>(form, "lnkDefeito").Margin);
    });
  }

  [Fact]
  public void Campos_de_texto_e_lista_mantem_as_propriedades_originais()
  {
    Sta.Executar(() =>
    {
      using var form = Criar();
      var resumo = Campo<TextBox>(form, "txtResumo");
      Assert.Equal(ModeloDefeito.LimiteResumo, resumo.MaxLength);
      Assert.Equal(DockStyle.Fill, resumo.Dock);
      var descricao = Campo<TextBox>(form, "txtDescricao");
      Assert.True(descricao.Multiline);
      Assert.True(descricao.AcceptsReturn);
      Assert.True(descricao.WordWrap);
      Assert.Equal(ScrollBars.Vertical, descricao.ScrollBars);
      Assert.Equal("Consolas", descricao.Font.Name);
      Assert.Equal(9.5f, descricao.Font.Size);
      var falhas = Campo<TextBox>(form, "txtFalhas");
      Assert.True(falhas.Multiline);
      Assert.True(falhas.ReadOnly);
      Assert.Equal(ScrollBars.Vertical, falhas.ScrollBars);
      Assert.Equal(Tema.Fundo, falhas.BackColor);
      var prints = Campo<ListView>(form, "lstPrints");
      Assert.Equal(View.LargeIcon, prints.View);
      Assert.True(prints.CheckBoxes);
      Assert.False(prints.MultiSelect);
      Assert.True(prints.HideSelection);
      Assert.True(prints.ShowItemToolTips);
      Assert.Equal(BorderStyle.FixedSingle, prints.BorderStyle);
      Assert.Equal(Tema.Superficie, prints.BackColor);
      Assert.Equal(new Size(128, 96), prints.LargeImageList!.ImageSize);
      Assert.Equal("Resumo", Campo<Control>(form, "rotResumo").Text);
      Assert.Equal("Descrição (wiki do Jira)", Campo<Control>(form, "rotDescricao").Text);
      Assert.Equal("Prints para anexar", Campo<Control>(form, "rotPrints").Text);
      Assert.Equal("Anexar o documento Word", Campo<Control>(form, "chkDocx").Text);
      Assert.Equal(new[] { "Restaurar modelo", "Marcar todos", "Desmarcar todos", "Copiar chave", "Reenviar anexos pendentes", "Criar defeito", "Fechar" },
        new[] { "btnRestaurar", "btnMarcar", "btnDesmarcar", "btnCopiar", "btnReenviar", "btnCriar", "btnFechar" }.Select(n => Campo<Control>(form, n).Text));
    });
  }

  [Fact]
  public void Miniaturas_e_pre_marcacao_sao_carregadas_e_o_contador_reflete_o_resumo()
  {
    Sta.Executar(() =>
    {
      using var form = Criar();
      var prints = Campo<ListView>(form, "lstPrints");
      Assert.Equal(3, prints.Items.Count);
      Assert.Equal(3, prints.LargeImageList!.Images.Count);
      Assert.All(prints.Items.Cast<ListViewItem>(), i => Assert.True(i.ImageIndex >= 0));
      Assert.Equal("Passo 1: Legenda 1", prints.Items[0].Text);
      var resumo = Campo<TextBox>(form, "txtResumo");
      Assert.NotEqual("", resumo.Text);
      Assert.Equal($"{resumo.Text.Length}/{ModeloDefeito.LimiteResumo}", Campo<Control>(form, "lblContador").Text);
      Assert.Contains("ABC-T1", Campo<TextBox>(form, "txtDescricao").Text);
      Assert.True(Campo<Control>(form, "btnCriar").Enabled);
    });
  }

  [Fact]
  public void Mostrar_e_fechar_a_tela_nao_derruba_as_miniaturas()
  {
    Sta.Executar(() =>
    {
      using var form = JanelaDeTeste.MostrarForaDaTela(Criar());
      var prints = Campo<ListView>(form, "lstPrints");
      Assert.Equal(3, prints.Items.Count);
      _ = prints.Items[0].Bounds;   // com o handle criado, o ImageList precisa ainda ter os bitmaps (bug "Parameter is not valid")
      form.Close();
    });
  }

  [Fact]
  public void Reenviar_abre_a_tela_so_para_os_anexos_pendentes()
  {
    Sta.Executar(() =>
    {
      var defeito = new DefeitoRegistrado { Chave = "ABC-9", Url = "https://jira.exemplo.test/browse/ABC-9", CriadoEm = DateTime.Now };
      defeito.ArquivosEnviados.Add(@"img\001.png");
      defeito.ArquivosPendentes.Add(@"img\002.png");
      defeito.NomesNoJira[@"img\002.png"] = "evidencia-002.png";
      using var form = Criar(defeito);
      foreach (var n in new[] { "txtResumo", "txtDescricao", "lstPrints", "chkDocx", "btnRestaurar", "btnMarcar", "btnDesmarcar", "btnCriar" })
        Assert.False(Campo<Control>(form, n).Enabled, n);
      Assert.Equal("Defeito criado", Campo<Control>(form, "btnCriar").Text);
      Assert.Equal("Defeito ABC-9 criado", Campo<Control>(form, "lnkDefeito").Text);
      Assert.True(Campo<Control>(form, "btnReenviar").Enabled);
      Assert.Contains("1 anexo(s)", Campo<Control>(form, "lblStatus").Text);
      Assert.Contains("evidencia-002.png: pendente", Campo<TextBox>(form, "txtFalhas").Text);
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
