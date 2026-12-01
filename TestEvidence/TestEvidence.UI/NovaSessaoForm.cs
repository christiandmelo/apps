using AppsCm.Compartilhado;
using AppsCm.Visual;
using TestEvidence.Models;

namespace TestEvidence.UI;

public sealed partial class NovaSessaoForm : FormTema
{
  private readonly ConfiguracaoApp _config;

  /// <summary>Dados preenchidos (ainda sem Id/Inicio: quem cria a sessão é o repositório).</summary>
  public SessaoEvidencia Dados { get; }

  /// <param name="modelo">Novo cenário: sessão já preenchida com os dados da tarefa (ver CenariosDaTarefa.NovoCenarioDe); null = nova evidência.</param>
  public NovaSessaoForm(ConfiguracaoApp config, SessaoEvidencia? modelo = null)
  {
    InitializeComponent();
    _config = config;
    Icon = IconeApp.Obter();
    // AcceptButton fica vazio de propósito: os campos multilinha do cabeçalho usam Enter

    if (modelo != null)
    {
      // novo cenário: parte dos dados da tarefa; só o cenário fica para a QA digitar
      Text = "Novo cenário";
      Dados = modelo;
      if (string.IsNullOrWhiteSpace(Dados.Testador))
        Dados.Testador = string.IsNullOrWhiteSpace(config.UltimoTestador) ? Environment.UserName : config.UltimoTestador;
    }
    else
    {
      Dados = new SessaoEvidencia();
      Dados.Testador = string.IsNullOrWhiteSpace(config.UltimoTestador) ? Environment.UserName : config.UltimoTestador;
      if (config.UltimoClienteId.Length > 0 && CatalogoClientes.Carregar().ClientePorId(config.UltimoClienteId) is { Ativo: true } ultimo)
      {
        Dados.ClienteId = ultimo.Id;
        Dados.Cliente = ultimo.Nome;
      }
      Dados.Ambiente = config.UltimoAmbiente;
      Dados.Etapas = new List<string>(config.EtapasPadrao);
      Dados.EtapaAtual = Dados.Etapas.FirstOrDefault() ?? "Antes";
    }
    cabecalho.UsarPassosComoEtapas = config.Jira.UsarPassosComoEtapas;
    cabecalho.Carregar(Dados, config.AmbientesUsados);

    if (modelo != null) Shown += (_, _) => cabecalho.FocarCenario();

    // altura ajustada ao conteúdo: cabeçalho + padding do corpo + rodapé
    ClientSize = new Size(ClientSize.Width, cabecalho.GetPreferredSize(new Size(pnlConteudo.Width, 0)).Height + pnlCorpo.Padding.Vertical + pnlRodape.Height);
  }

  private void btnIniciar_Click(object? sender, EventArgs e) => Confirmar();

  private void Confirmar()
  {
    if (cabecalho.Tarefa.Length == 0)
    {
      MessageBox.Show(this, "Informe a tarefa.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }
    cabecalho.Aplicar(Dados);

    _config.UltimoTestador = Dados.Testador;
    if (Dados.ClienteId.Length > 0) _config.UltimoClienteId = Dados.ClienteId;
    _config.UltimoAmbiente = Dados.Ambiente;
    if (Dados.Ambiente.Length > 0 && !_config.AmbientesUsados.Contains(Dados.Ambiente))
      _config.AmbientesUsados.Insert(0, Dados.Ambiente);
    _config.Salvar();

    DialogResult = DialogResult.OK;
  }
}
