using System.ComponentModel;
using AppsCm.Compartilhado;
using AppsCm.Visual;

namespace AppsCm.Compartilhado.UI;

/// <summary>Cadastro de clientes e projetos (clientes.json): árvore, filtro por cliente, mostrar inativos, novo cliente/projeto, renomear,
/// chave do Jira e desativar/reativar. É o mesmo controle na aba das Configurações gerais do shell e na tela do cadastro dos apps.
/// Atualiza sozinho quando o <see cref="CatalogoClientes.Alterado"/> dispara (outro app mexeu no catálogo).</summary>
public sealed partial class CatalogoClientesControl : UserControl
{
  private sealed record NoCatalogo(string ClienteId, string? ProjetoId);

  /// <summary>Quem aparece como "criado por" nos clientes e projetos criados por este controle (ex.: "shell", "test-evidence").</summary>
  [DefaultValue("shell"), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public string CriadoPor { get; set; } = "shell";

  public CatalogoClientesControl()
  {
    InitializeComponent();
    // o designer do Visual Studio instancia o controle: nada de ler arquivos nem assinar eventos estáticos nesse caso
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
    AtualizarBotoes();
    Recarregar();
  }

  // a assinatura segue o handle: sai do evento estático quando a tela é destruída (o controle não tem FormClosed próprio)
  protected override void OnHandleCreated(EventArgs e)
  {
    base.OnHandleCreated(e);
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
    CatalogoClientes.Alterado -= AoAlterarCatalogo;
    CatalogoClientes.Alterado += AoAlterarCatalogo;
  }

  protected override void OnHandleDestroyed(EventArgs e)
  {
    CatalogoClientes.Alterado -= AoAlterarCatalogo;
    base.OnHandleDestroyed(e);
  }

  // ---------- eventos ----------

  private void btnNovoCliente_Click(object? sender, EventArgs e) => NovoCliente();
  private void btnNovoProjeto_Click(object? sender, EventArgs e) => NovoProjeto();
  private void btnRenomear_Click(object? sender, EventArgs e) => Renomear();
  private void btnAlternarAtivo_Click(object? sender, EventArgs e) => AlternarAtivo();
  private void btnChaveJira_Click(object? sender, EventArgs e) => DefinirChaveJira();
  private void chkMostrarInativos_CheckedChanged(object? sender, EventArgs e) => Recarregar();
  private void txtFiltroCliente_TextChanged(object? sender, EventArgs e) => Recarregar();
  private void arvore_AfterSelect(object? sender, TreeViewEventArgs e) => AtualizarBotoes();

  // ---------- catálogo ----------

  private void AoAlterarCatalogo(object? sender, EventArgs e)
  {
    // lambda: o grupo de métodos viraria um delegate de 2 parâmetros (os opcionais) e o BeginInvoke sem argumentos quebraria
    if (IsHandleCreated && !IsDisposed) BeginInvoke(() => Recarregar());
  }

  private NoCatalogo? Selecao => arvore.SelectedNode?.Tag as NoCatalogo;

  private void Recarregar(string? selecionarCliente = null, string? selecionarProjeto = null)
  {
    var anterior = selecionarCliente != null ? new NoCatalogo(selecionarCliente, selecionarProjeto) : Selecao;
    var catalogo = CatalogoClientes.Carregar();
    var inativos = chkMostrarInativos.Checked;
    var filtro = txtFiltroCliente.Text.Trim();

    lblAvisoCatalogo.Text = catalogo.Aviso ?? "";
    lblAvisoCatalogo.Visible = catalogo.Aviso != null;

    arvore.BeginUpdate();
    arvore.Nodes.Clear();
    TreeNode? escolhido = null;
    foreach (var cliente in catalogo.Clientes.Where(c => (inativos || c.Ativo) && ContemTexto(c.Nome, filtro)).OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase))
    {
      var no = CriarNo(cliente.Nome, cliente.CriadoPor, cliente.Ativo, new NoCatalogo(cliente.Id, null));
      arvore.Nodes.Add(no);
      if (anterior is { ProjetoId: null } a && a.ClienteId == cliente.Id) escolhido = no;

      foreach (var projeto in cliente.Projetos.Where(p => inativos || p.Ativo).OrderBy(p => p.Nome, StringComparer.CurrentCultureIgnoreCase))
      {
        var texto = projeto.JiraProjetoChave is { Length: > 0 } ? $"{projeto.Nome}  [{projeto.JiraProjetoChave}]" : projeto.Nome;
        var filho = CriarNo(texto, projeto.CriadoPor, projeto.Ativo && cliente.Ativo, new NoCatalogo(cliente.Id, projeto.Id));
        no.Nodes.Add(filho);
        if (anterior is { ProjetoId: not null } b && b.ProjetoId == projeto.Id) escolhido = filho;
      }
      no.Expand();
    }
    arvore.EndUpdate();
    if (escolhido != null) arvore.SelectedNode = escolhido;
    AtualizarBotoes();
  }

  /// <summary>Contém o trecho, sem diferenciar maiúsculas nem acentos (filtro vazio aceita tudo).</summary>
  private static bool ContemTexto(string texto, string trecho) =>
    trecho.Length == 0 || System.Globalization.CultureInfo.CurrentCulture.CompareInfo.IndexOf(texto, trecho,
      System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) >= 0;

  private static TreeNode CriarNo(string nome, string criadoPor, bool ativo, NoCatalogo tag)
  {
    var texto = criadoPor.Length > 0 ? $"{nome}   (criado por {criadoPor})" : nome;
    return new TreeNode(texto) { Tag = tag, ForeColor = ativo ? Tema.Texto : Tema.TextoSecundario };
  }

  private void AtualizarBotoes()
  {
    var sel = Selecao;
    btnNovoProjeto.Enabled = sel != null;
    btnRenomear.Enabled = sel != null;
    btnAlternarAtivo.Enabled = sel != null;
    btnChaveJira.Enabled = sel?.ProjetoId != null;

    var ativo = true;
    if (sel != null)
    {
      var catalogo = CatalogoClientes.Carregar();
      var cliente = catalogo.ClientePorId(sel.ClienteId);
      ativo = sel.ProjetoId == null ? cliente?.Ativo ?? true : catalogo.ProjetoPorId(sel.ClienteId, sel.ProjetoId)?.Ativo ?? true;
    }
    btnAlternarAtivo.Text = ativo ? "Desativar" : "Reativar";
  }

  private string Titulo => FindForm()?.Text ?? "Clientes e projetos";

  private void Executar(Action acao, string? clienteParaSelecionar = null, string? projetoParaSelecionar = null)
  {
    try
    {
      acao();
    }
    catch (ConfiguracaoCompartilhadaException ex)
    {
      MessageBox.Show(this, ex.Message, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    Recarregar(clienteParaSelecionar, projetoParaSelecionar);
  }

  private void NovoCliente()
  {
    var nome = EntradaTexto.Perguntar(this, "Novo cliente", "Nome do cliente:");
    if (nome == null) return;
    Cliente? criado = null;
    Executar(() => criado = CatalogoClientes.ObterOuCriarCliente(nome, CriadoPor));
    if (criado != null) Recarregar(criado.Id);
  }

  private void NovoProjeto()
  {
    if (Selecao is not { } sel) return;
    var nome = EntradaTexto.Perguntar(this, "Novo projeto", "Nome do projeto:");
    if (nome == null) return;
    Projeto? criado = null;
    Executar(() => criado = CatalogoClientes.ObterOuCriarProjeto(sel.ClienteId, nome, CriadoPor));
    if (criado != null) Recarregar(sel.ClienteId, criado.Id);
  }

  private void Renomear()
  {
    if (Selecao is not { } sel) return;
    var catalogo = CatalogoClientes.Carregar();
    var atual = sel.ProjetoId == null
      ? catalogo.ClientePorId(sel.ClienteId)?.Nome
      : catalogo.ProjetoPorId(sel.ClienteId, sel.ProjetoId)?.Nome;
    var nome = EntradaTexto.Perguntar(this, "Renomear", "Novo nome:", atual ?? "");
    if (nome == null) return;
    Executar(() => CatalogoClientes.Renomear(sel.ClienteId, sel.ProjetoId, nome), sel.ClienteId, sel.ProjetoId);
  }

  private void AlternarAtivo()
  {
    if (Selecao is not { } sel) return;
    var reativar = btnAlternarAtivo.Text == "Reativar";
    if (!reativar)
    {
      var alvo = sel.ProjetoId == null ? "o cliente" : "o projeto";
      if (MessageBox.Show(this, $"Desativar {alvo}? Ele some dos combos, mas o que já foi gravado nos apps continua valendo.",
            Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
    }
    Executar(() => CatalogoClientes.DefinirAtivo(sel.ClienteId, sel.ProjetoId, reativar), sel.ClienteId, sel.ProjetoId);
  }

  private void DefinirChaveJira()
  {
    if (Selecao is not { ProjetoId: not null } sel) return;
    var atual = CatalogoClientes.Carregar().ProjetoPorId(sel.ClienteId, sel.ProjetoId)?.JiraProjetoChave ?? "";
    var chave = EntradaTexto.Perguntar(this, "Chave do Jira", "Chave do projeto no Jira (vazio remove):", atual);
    if (chave == null) return;
    Executar(() => CatalogoClientes.DefinirChaveJira(sel.ClienteId, sel.ProjetoId, chave), sel.ClienteId, sel.ProjetoId);
  }
}

/// <summary>Diálogo de uma linha de texto, no padrão visual do tema.</summary>
internal static class EntradaTexto
{
  /// <summary>Retorna o texto digitado (aparado, pode ser vazio) ou null se cancelado.</summary>
  public static string? Perguntar(IWin32Window dono, string titulo, string mensagem, string valorInicial = "")
  {
    using var form = new Form { Text = titulo, ClientSize = new Size(420, 160) };
    var texto = new TextBox { Text = valorInicial, Dock = DockStyle.Top };
    Tema.EstilizarCampo(texto);
    var rotulo = Tema.Rotulo(mensagem);
    rotulo.Dock = DockStyle.Top;
    var ok = Tema.BotaoPrimario("OK");
    ok.DialogResult = DialogResult.OK;
    var cancelar = Tema.BotaoSecundario("Cancelar");
    cancelar.DialogResult = DialogResult.Cancel;

    var corpo = new Panel();
    corpo.Controls.Add(texto);
    corpo.Controls.Add(rotulo);
    Tema.Dialogo(form, corpo, ok, cancelar);
    form.Shown += (_, _) => texto.Focus();
    return form.ShowDialog(dono) == DialogResult.OK ? texto.Text.Trim() : null;
  }
}
