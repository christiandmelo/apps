using System.Reflection;
using AppsCm.Visual;
using TestEvidence.Models;
using TestEvidence.Services;
using TestEvidence.UI;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Confere que o RevisaoForm (partial class + .Designer.cs) monta os controles esperados, cria os cartões dos prints em código
/// e mantém o comportamento original (salvar silencioso ao fechar, botões, resultado, observações).
/// Usa pasta temporária, nunca os dados reais; não clica em Salvar, Gerar documento nem Registrar defeito (abririam caixas de mensagem ou o Jira).</summary>
[Collection("CatalogoCompartilhado")]
public sealed class RevisaoFormDesignerTests : IDisposable
{
  private const string Tela = "RevisaoForm";
  private readonly PastaCompartilhadaTemporaria _pasta = new();

  public void Dispose() => _pasta.Dispose();

  private static readonly (string Nome, Type Tipo)[] Controles =
  {
    ("pnlDireita", typeof(Panel)), ("crtLista", typeof(Cartao)), ("flpEvidencias", typeof(FlowLayoutPanel)),
    ("pnlEsquerda", typeof(Panel)), ("grpObservacoes", typeof(GroupBox)), ("txtObservacoes", typeof(TextBox)),
    ("pnlEspacoBaixo", typeof(Panel)), ("grpResultado", typeof(GroupBox)), ("flpResultado", typeof(FlowLayoutPanel)),
    ("rbAprovado", typeof(RadioButton)), ("rbReprovado", typeof(RadioButton)), ("rbRessalvas", typeof(RadioButton)),
    ("pnlEspacoCima", typeof(Panel)), ("pnlTopoEsquerda", typeof(Panel)), ("cabecalho", typeof(CabecalhoSessaoPanel)),
    ("pnlRodape", typeof(FaixaComBorda)), ("flpBotoesEsquerda", typeof(FlowLayoutPanel)),
    ("btnVoltar", typeof(BotaoSecundario)), ("btnAtualizar", typeof(BotaoSecundario)), ("btnNovoCenario", typeof(BotaoSecundario)), ("btnDefeito", typeof(BotaoSecundario)), ("btnAjustarHorario", typeof(BotaoSecundario)),
    ("flpBotoesDireita", typeof(FlowLayoutPanel)), ("btnSalvar", typeof(BotaoSecundario)), ("btnGerar", typeof(BotaoPrimario)),
  };

  private static T Campo<T>(object form, string nome) => (T)DesignerEstilo.Campo(form, nome)!;

  private (SessaoEvidencia Sessao, SessaoRepository Repo) Preparar(bool comPrints = true, ResultadoTeste resultado = ResultadoTeste.Pendente, string jiraChave = "")
  {
    var repo = new SessaoRepository(Path.Combine(_pasta.Pasta, "sessoes"));
    var sessao = new SessaoEvidencia
    {
      Tarefa = "ABC-1", Titulo = "Título", Requisito = "Requisito", Cenario = "Cenário", Ambiente = "Homologação", Testador = "QA",
      Observacoes = "Observação", Resultado = resultado, JiraChave = jiraChave, Etapas = new List<string> { "Antes", "Execução", "Resultado" },
    };
    repo.Criar(sessao);
    if (comPrints)
    {
      string[] etapas = { "Antes", "Execução", "Execução", "Resultado" };
      for (var i = 1; i <= etapas.Length; i++)
        sessao.Evidencias.Add(new Evidencia { Ordem = i, Etapa = etapas[i - 1], ArquivoImagem = Path.Combine("img", $"{i:000}.png"), Legenda = $"Legenda {i}", CapturadoEm = new DateTime(2026, 11, 30, 9, i, 0) });
      repo.Salvar(sessao);
    }
    return (sessao, repo);
  }

  private RevisaoForm Criar(SessaoEvidencia sessao, SessaoRepository repo) => new(sessao, repo, new ConfiguracaoApp(), null);

  [Fact]
  public void InitializeComponent_cria_todos_os_controles_com_os_nomes_esperados()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      DesignerEstilo.Controles(form, Controles);
    });
  }

  [Fact]
  public void Janela_mantem_o_comportamento_original()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      Assert.Equal("Revisão — ABC-1", form.Text);
      Assert.Equal(FormStartPosition.CenterScreen, form.StartPosition);
      Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
      Assert.Equal(new Size(form.LogicalToDeviceUnits(900), form.LogicalToDeviceUnits(520)), form.MinimumSize);
      Assert.Equal(FormBorderStyle.Sizable, form.FormBorderStyle);
      Assert.True(form.MaximizeBox);
      Assert.Null(form.AcceptButton);   // os campos multilinha usam Enter; fechar já salva
      Assert.Null(form.CancelButton);
      Assert.Equal(new[] { "pnlDireita", "pnlEsquerda", "pnlRodape" }, form.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "pnlDireita").Dock);
      Assert.Equal(DockStyle.Left, Campo<Control>(form, "pnlEsquerda").Dock);
      Assert.Equal(DockStyle.Bottom, Campo<Control>(form, "pnlRodape").Dock);
      Assert.Equal(form.LogicalToDeviceUnits(880), Campo<Control>(form, "pnlEsquerda").Width);   // 520 + 360 de largura extra (30% da janela)
      Assert.Equal(new Padding(20, 16, 8, 16), Campo<Control>(form, "pnlEsquerda").Padding);
      Assert.Equal(new Padding(8, 16, 20, 16), Campo<Control>(form, "pnlDireita").Padding);
    });
  }

  [Fact]
  public void Painel_esquerdo_empilha_cabecalho_resultado_e_observacoes_como_antes()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      var esquerda = Campo<Control>(form, "pnlEsquerda");
      // ordem de tab do original = ordem das caixas no painel (Observações primeiro)
      Assert.Equal(new[] { "grpObservacoes", "pnlEspacoBaixo", "grpResultado", "pnlEspacoCima", "pnlTopoEsquerda" },
        esquerda.Controls.Cast<Control>().OrderBy(c => c.TabIndex).Select(c => c.Name));
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "grpObservacoes").Dock);
      foreach (var nome in new[] { "pnlEspacoBaixo", "pnlEspacoCima", "grpResultado", "pnlTopoEsquerda" })
        Assert.Equal(DockStyle.Top, Campo<Control>(form, nome).Dock);
      Assert.Equal(12, Campo<Control>(form, "pnlEspacoCima").Height);
      Assert.Equal(12, Campo<Control>(form, "pnlEspacoBaixo").Height);
      Assert.Equal(62, Campo<Control>(form, "grpResultado").Height);
      Assert.Equal(new Padding(8, 4, 8, 8), Campo<Control>(form, "grpResultado").Padding);
      Assert.Equal(new Padding(10, 6, 10, 10), Campo<Control>(form, "grpObservacoes").Padding);
      Assert.Equal("Resultado", Campo<Control>(form, "grpResultado").Text);
      Assert.Equal("Observações", Campo<Control>(form, "grpObservacoes").Text);
      var obs = Campo<TextBox>(form, "txtObservacoes");
      Assert.True(obs.Multiline);
      Assert.True(obs.AcceptsReturn);
      Assert.Equal(ScrollBars.None, obs.ScrollBars);
      Assert.Equal(DockStyle.Fill, obs.Dock);
      var fluxo = Campo<FlowLayoutPanel>(form, "flpResultado");
      Assert.Equal(new[] { "rbAprovado", "rbReprovado", "rbRessalvas" }, fluxo.Controls.Cast<Control>().Select(c => c.Name));
      Assert.False(fluxo.WrapContents);
      Assert.Equal(new[] { "Aprovado", "Reprovado", "Com ressalvas" }, fluxo.Controls.Cast<Control>().Select(c => c.Text));
      Assert.All(fluxo.Controls.Cast<RadioButton>(), r => { Assert.True(r.AutoSize); Assert.Equal(new Padding(0, 3, 18, 3), r.Margin); });
      // o painel esquerdo rola quando a janela fica menor que o conteúdo (tela pequena ou DPI alto)
      Assert.True(Campo<ScrollableControl>(form, "pnlEsquerda").AutoScroll);
      Assert.True(Campo<ScrollableControl>(form, "pnlEsquerda").AutoScrollMinSize.Height > 0);
      // o cabeçalho cresce dentro de um painel que acompanha a altura dele (a dica de cliente novo não corta as Etapas)
      var topo = Campo<Panel>(form, "pnlTopoEsquerda");
      Assert.True(topo.AutoSize);
      Assert.Equal(DockStyle.Top, Campo<Control>(form, "cabecalho").Dock);
      Assert.True(Campo<CabecalhoSessaoPanel>(form, "cabecalho").ComEtapas);
    });
  }

  [Fact]
  public void Rodape_tem_os_botoes_na_ordem_original()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      Assert.True(Campo<FaixaComBorda>(form, "pnlRodape").BordaEmCima);
      Assert.Equal(new Padding(20, 14, 20, 0), Campo<Control>(form, "pnlRodape").Padding);
      Assert.Equal(new[] { "btnVoltar", "btnAtualizar", "btnNovoCenario", "btnDefeito", "btnAjustarHorario" },
        Campo<FlowLayoutPanel>(form, "flpBotoesEsquerda").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new[] { "Voltar a evidenciar", "Atualizar do Jira", "Novo cenário", "Registrar defeito", "Ajustar horário" },
        Campo<FlowLayoutPanel>(form, "flpBotoesEsquerda").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(new[] { "btnSalvar", "btnGerar" }, Campo<FlowLayoutPanel>(form, "flpBotoesDireita").Controls.Cast<Control>().Select(c => c.Name));
      Assert.Equal(new[] { "Salvar", "Gerar documento" }, Campo<FlowLayoutPanel>(form, "flpBotoesDireita").Controls.Cast<Control>().Select(c => c.Text));
      Assert.Equal(DockStyle.Fill, Campo<Control>(form, "flpBotoesEsquerda").Dock);
      Assert.Equal(DockStyle.Right, Campo<Control>(form, "flpBotoesDireita").Dock);
      Assert.True(Campo<FlowLayoutPanel>(form, "flpBotoesDireita").AutoSize);
      Assert.False(Campo<FlowLayoutPanel>(form, "flpBotoesEsquerda").WrapContents);
      Assert.False(Campo<FlowLayoutPanel>(form, "flpBotoesDireita").WrapContents);
      Assert.Equal(Padding.Empty, Campo<Control>(form, "btnGerar").Margin);
      // as ações ligadas aos botões existem e estão assinadas no Designer
      var designer = DesignerEstilo.Designer(Tela);
      foreach (var botao in new[] { "btnVoltar", "btnAtualizar", "btnNovoCenario", "btnDefeito", "btnAjustarHorario", "btnSalvar", "btnGerar" })
      {
        Assert.Contains($"this.{botao}.Click += new System.EventHandler(this.{botao}_Click);", designer);
        Assert.NotNull(typeof(RevisaoForm).GetMethod($"{botao}_Click", BindingFlags.Instance | BindingFlags.NonPublic));
      }
      Assert.Contains("this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RevisaoForm_FormClosing);", designer);
      Assert.Contains("this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RevisaoForm_FormClosed);", designer);
      Assert.Contains("this.flpEvidencias.SizeChanged += new System.EventHandler(this.flpEvidencias_SizeChanged);", designer);
    });
  }

  [Fact]
  public void Carrega_resultado_observacoes_e_campos_da_sessao()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar(resultado: ResultadoTeste.ComRessalvas);
      using var form = Criar(sessao, repo);
      Assert.False(Campo<RadioButton>(form, "rbAprovado").Checked);
      Assert.False(Campo<RadioButton>(form, "rbReprovado").Checked);
      Assert.True(Campo<RadioButton>(form, "rbRessalvas").Checked);
      Assert.Equal("Observação", Campo<TextBox>(form, "txtObservacoes").Text);
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.Equal("ABC-1", cabecalho.Tarefa);
      Assert.Equal("Título", Campo<TextBox>(cabecalho, "txtTitulo").Text);
      Assert.Equal("Antes" + Environment.NewLine + "Execução" + Environment.NewLine + "Resultado", Campo<TextBox>(cabecalho, "txtEtapas").Text);

      var (pendente, repo2) = Preparar(resultado: ResultadoTeste.Pendente);
      using var form2 = Criar(pendente, repo2);
      Assert.All(new[] { "rbAprovado", "rbReprovado", "rbRessalvas" }, n => Assert.False(Campo<RadioButton>(form2, n).Checked));
    });
  }

  [Fact]
  public void Botao_Atualizar_do_Jira_so_aparece_com_tarefa_importada_e_Registrar_defeito_segue_o_Jira()
  {
    Sta.Executar(() =>
    {
      var (manual, repoManual) = Preparar();
      using (var form = JanelaDeTeste.MostrarForaDaTela(Criar(manual, repoManual)))
      {
        Assert.False(Campo<Control>(form, "btnAtualizar").Visible);
        Assert.False(Campo<Control>(form, "btnDefeito").Enabled);   // sem Jira
      }

      PastaCompartilhadaTemporaria.ConfigurarJiraDeMentira();
      var (importada, repoImportada) = Preparar(jiraChave: "ABC-1");
      using (var form = JanelaDeTeste.MostrarForaDaTela(Criar(importada, repoImportada)))
      {
        Assert.True(Campo<Control>(form, "btnAtualizar").Visible);
        Assert.True(Campo<Control>(form, "btnDefeito").Enabled);
      }

      var (soManualComJira, repoSoManual) = Preparar();
      using (var form = Criar(soManualComJira, repoSoManual))
        Assert.False(Campo<Control>(form, "btnDefeito").Enabled);   // Jira configurado, mas a evidência não veio de uma tarefa
    });
  }

  [Fact]
  public void Botao_Ajustar_horario_fica_escondido_por_padrao_e_so_aparece_com_a_opcao_ligada()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using (var form = JanelaDeTeste.MostrarForaDaTela(Criar(sessao, repo)))
        Assert.False(Campo<Control>(form, "btnAjustarHorario").Visible);

      using (var form = JanelaDeTeste.MostrarForaDaTela(new RevisaoForm(sessao, repo, new ConfiguracaoApp { PermitirAjusteHorario = true }, null)))
        Assert.True(Campo<Control>(form, "btnAjustarHorario").Visible);
    });
  }

  [Fact]
  public void Janela_mais_larga_campos_longos_maiores_e_sem_Ambiente()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      Assert.Equal(form.LogicalToDeviceUnits(new Size(1560, 800)), form.ClientSize);   // 30% mais larga que os 1200 originais
      Assert.Equal(form.LogicalToDeviceUnits(680), Campo<Control>(form, "pnlDireita").Width);   // o painel dos prints fica como estava
      var cabecalho = Campo<CabecalhoSessaoPanel>(form, "cabecalho");
      Assert.Null(DesignerEstilo.Campo(cabecalho, "cboAmbiente"));
      var linhas = Campo<TableLayoutPanel>(cabecalho, "tblCampos").RowStyles;
      Assert.Equal(form.LogicalToDeviceUnits(120), linhas[4].Height);   // Requisito
      Assert.Equal(form.LogicalToDeviceUnits(120), linhas[5].Height);   // Cenário / Pré-condições
      Assert.Equal(form.LogicalToDeviceUnits(120), Campo<Control>(form, "grpObservacoes").Height);   // Observações menor; a altura total não muda
      Assert.Equal(form.LogicalToDeviceUnits(738), Campo<Control>(form, "pnlEsquerda").Height);
    });
  }

  [Fact]
  public void Cartoes_dos_prints_sao_criados_em_codigo_agrupados_por_etapa()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      var lista = Campo<FlowLayoutPanel>(form, "flpEvidencias");
      var itens = lista.Controls.Cast<Control>().ToList();
      // um título por etapa com prints, e um cartão por print
      Assert.Equal(new[] { "Antes", "Execução", "Resultado" }, itens.OfType<Label>().Select(l => l.Text));
      Assert.Equal(4, itens.OfType<Cartao>().Count());
      Assert.Equal(new[] { typeof(Label), typeof(Cartao), typeof(Label), typeof(Cartao), typeof(Cartao), typeof(Label), typeof(Cartao) }, itens.Select(c => c.GetType()));
      Assert.Equal(FlowDirection.TopDown, lista.FlowDirection);
      Assert.False(lista.WrapContents);
      Assert.True(lista.AutoScroll);
      Assert.Equal(Tema.Superficie, lista.BackColor);
      Assert.Equal(new Padding(8, 4, 8, 4), lista.Padding);

      var cartao = itens.OfType<Cartao>().First();
      Assert.Equal(form.LogicalToDeviceUnits(128), cartao.Height);   // 128 px no layout de 96 DPI, escalado como o resto
      Assert.Equal(new Padding(0, form.LogicalToDeviceUnits(2), 0, form.LogicalToDeviceUnits(8)), cartao.Margin);
      Assert.Single(cartao.Controls.OfType<PictureBox>());
      Assert.Single(cartao.Controls.OfType<ComboBox>());
      Assert.Equal(new[] { "↑", "↓", "Excluir" }, cartao.Controls.OfType<Button>().OrderBy(b => b.Left).Select(b => b.Text));
      Assert.Equal("Legenda 1", cartao.Controls.OfType<TextBox>().Single().Text);
      var combo = cartao.Controls.OfType<ComboBox>().Single();
      Assert.Equal("Antes", combo.SelectedItem);
      Assert.Equal(new[] { "Antes", "Execução", "Resultado" }, combo.Items.Cast<string>());
      // primeiro do grupo não sobe; único do grupo não desce
      var botoes = cartao.Controls.OfType<Button>().ToDictionary(b => b.Text);
      Assert.False(botoes["↑"].Enabled);
      Assert.False(botoes["↓"].Enabled);
      var segundoGrupo = itens.OfType<Cartao>().Skip(1).Select(c => c.Controls.OfType<Button>().ToDictionary(b => b.Text)).ToList();
      Assert.False(segundoGrupo[0]["↑"].Enabled);
      Assert.True(segundoGrupo[0]["↓"].Enabled);
      Assert.True(segundoGrupo[1]["↑"].Enabled);
      Assert.False(segundoGrupo[1]["↓"].Enabled);
    });
  }

  [Fact]
  public void Sem_prints_mostra_o_aviso()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar(comPrints: false);
      using var form = Criar(sessao, repo);
      var itens = Campo<FlowLayoutPanel>(form, "flpEvidencias").Controls.Cast<Control>().ToList();
      var aviso = Assert.IsType<Label>(Assert.Single(itens));
      Assert.Equal("Nenhuma evidência capturada.", aviso.Text);
    });
  }

  [Fact]
  public void Cartoes_ocupam_a_largura_da_lista_com_a_tela_visivel()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = JanelaDeTeste.MostrarForaDaTela(Criar(sessao, repo));
      var lista = Campo<FlowLayoutPanel>(form, "flpEvidencias");
      var largura = Math.Max(form.LogicalToDeviceUnits(300), lista.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - form.LogicalToDeviceUnits(8));
      Assert.All(lista.Controls.OfType<Cartao>(), c => Assert.Equal(largura, c.Width));
    });
  }

  [Fact]
  public void Subir_e_Descer_troca_a_ordem_e_salva_a_sessao()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = JanelaDeTeste.MostrarForaDaTela(Criar(sessao, repo));
      var lista = Campo<FlowLayoutPanel>(form, "flpEvidencias");
      var primeiroDaExecucao = lista.Controls.OfType<Cartao>().Skip(1).First();
      DesignerEstilo.Clicar(primeiroDaExecucao.Controls.OfType<Button>().Single(b => b.Text == "↓"));
      var salva = repo.Carregar(sessao.Id)!;
      Assert.Equal(new[] { "Legenda 1", "Legenda 3", "Legenda 2", "Legenda 4" }, salva.Evidencias.OrderBy(e => e.Ordem).Select(e => e.Legenda));
    });
  }

  [Fact]
  public void Editar_a_legenda_do_cartao_atualiza_a_evidencia()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      using var form = Criar(sessao, repo);
      var cartao = Campo<FlowLayoutPanel>(form, "flpEvidencias").Controls.OfType<Cartao>().First();
      cartao.Controls.OfType<TextBox>().Single().Text = "  Nova legenda  ";
      Assert.Equal("Nova legenda", sessao.Evidencias.OrderBy(e => e.Ordem).First().Legenda);
    });
  }

  [Fact]
  public void Fechar_a_tela_salva_em_silencio_resultado_e_observacoes()
  {
    Sta.Executar(() =>
    {
      var (sessao, repo) = Preparar();
      var form = JanelaDeTeste.MostrarForaDaTela(Criar(sessao, repo));
      Campo<RadioButton>(form, "rbReprovado").Checked = true;
      Campo<TextBox>(form, "txtObservacoes").Text = "  Falhou no juros  ";
      Campo<TextBox>(Campo<CabecalhoSessaoPanel>(form, "cabecalho"), "txtTitulo").Text = "Novo título";
      form.Close();
      var salva = repo.Carregar(sessao.Id)!;
      Assert.Equal(ResultadoTeste.Reprovado, salva.Resultado);
      Assert.Equal("Falhou no juros", salva.Observacoes);
      Assert.Equal("Novo título", salva.Titulo);
      Assert.Equal(4, salva.Evidencias.Count);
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
