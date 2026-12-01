using System.ComponentModel;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using AppsCm.Compartilhado;
using AppsCm.Visual;

namespace AppsCm.Shell;

/// <summary>Configurações gerais do shell: conexão com o Jira (jira.json) e cadastro de clientes e projetos (clientes.json).</summary>
public sealed partial class ConfiguracoesGeraisForm : FormTema
{
  private const string Origem = "shell";
  private readonly ConexaoJira _jira = ConexaoJira.Carregar();
  private bool _tokenAlterado;

  private sealed record NoCatalogo(string ClienteId, string? ProjetoId);

  public ConfiguracoesGeraisForm()
  {
    InitializeComponent();
    Tema.EstilizarCampo(numTimeout);   // não há controle do tema para o NumericUpDown
    // AcceptButton fica vazio de propósito (como no Tema.Dialogo original)
    AtualizarRodape();
    // o designer do Visual Studio instancia a tela: nada de ler arquivos nem assinar eventos estáticos nesse caso
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

    CarregarJira();
    Recarregar();
    CatalogoClientes.Alterado += AoAlterarCatalogo;
  }

  // o rodapé acompanha a aba: "Salvar Jira" só faz sentido na aba Jira (o catálogo grava a cada ação)
  private void AtualizarRodape() => btnSalvar.Visible = abas.SelectedTab == tabJira;

  // ---------- eventos ----------

  private void btnSalvar_Click(object? sender, EventArgs e) => SalvarJira();
  private void abas_SelectedIndexChanged(object? sender, EventArgs e) => AtualizarRodape();
  private void btnNovoCliente_Click(object? sender, EventArgs e) => NovoCliente();
  private void btnNovoProjeto_Click(object? sender, EventArgs e) => NovoProjeto();
  private void btnRenomear_Click(object? sender, EventArgs e) => Renomear();
  private void btnAlternarAtivo_Click(object? sender, EventArgs e) => AlternarAtivo();
  private void btnChaveJira_Click(object? sender, EventArgs e) => DefinirChaveJira();
  private void chkMostrarInativos_CheckedChanged(object? sender, EventArgs e) => Recarregar();
  private void txtFiltroCliente_TextChanged(object? sender, EventArgs e) => Recarregar();
  private void arvore_AfterSelect(object? sender, TreeViewEventArgs e) => AtualizarBotoes();
  private async void btnTestar_Click(object? sender, EventArgs e) => await TestarConexaoAsync();
  private void txtToken_TextChanged(object? sender, EventArgs e) => _tokenAlterado = true;
  private void ConfiguracoesGeraisForm_FormClosed(object? sender, FormClosedEventArgs e) => CatalogoClientes.Alterado -= AoAlterarCatalogo;

  // ---------- Jira ----------

  private void CarregarJira()
  {
    txtUrl.Text = _jira.Url;
    txtHeaders.Text = string.Join(Environment.NewLine, ConexaoJira.ListarHeaders(_jira.HeadersExtras));
    chkVerificarSsl.Checked = _jira.VerificarSsl;
    numTimeout.Value = Math.Clamp(_jira.TimeoutSegundos, (int)numTimeout.Minimum, (int)numTimeout.Maximum);
    txtToken.PlaceholderText = _jira.Token() != null ? "(token salvo, digite para trocar)" : "";
    _tokenAlterado = false;

    lblAvisoJira.Text = _jira.VersaoMaisNova
      ? "A configuração do Jira foi criada por uma versão mais nova do apps-cm e não pode ser alterada por esta versão."
      : !_jira.Configurada && string.IsNullOrWhiteSpace(_jira.Url)
        ? "Jira desligado: informe a URL e o token."
        : !string.IsNullOrEmpty(_jira.TokenProtegido) && _jira.Token() == null
          ? "Token não configurado: o token salvo não pôde ser lido neste usuário/máquina. Digite-o novamente."
          : "";
    lblAvisoJira.Visible = lblAvisoJira.Text.Length > 0;
  }

  /// <summary>Monta uma conexão a partir dos campos da tela (sem gravar). Retorna null e avisa se algo for inválido.</summary>
  private ConexaoJira? LerCamposJira()
  {
    var url = txtUrl.Text.Trim().TrimEnd('/');
    if (url.Length > 0 && !ConexaoJira.UrlValida(url))
    {
      MessageBox.Show(this, "Informe uma URL completa, começando com http:// ou https://.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return null;
    }

    var conexao = new ConexaoJira
    {
      Url = url,
      TokenProtegido = _jira.TokenProtegido,
      HeadersExtras = string.Join("\n", txtHeaders.Lines.Select(l => l.Trim()).Where(l => l.Length > 0)),
      VerificarSsl = chkVerificarSsl.Checked,
      TimeoutSegundos = (int)numTimeout.Value,
    };
    if (_tokenAlterado && txtToken.Text.Length > 0) conexao.DefinirToken(txtToken.Text.Trim());
    return conexao;
  }

  private void SalvarJira()
  {
    if (LerCamposJira() is not { } conexao) return;
    try
    {
      conexao.Salvar();
    }
    catch (ConfiguracaoCompartilhadaException ex)
    {
      MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return;
    }
    _jira.Url = conexao.Url;
    _jira.TokenProtegido = conexao.TokenProtegido;
    _jira.HeadersExtras = conexao.HeadersExtras;
    _jira.VerificarSsl = conexao.VerificarSsl;
    _jira.TimeoutSegundos = conexao.TimeoutSegundos;
    txtToken.Clear();
    CarregarJira();
    MessageBox.Show(this, "Configuração do Jira salva.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
  }

  private async Task TestarConexaoAsync()
  {
    if (LerCamposJira() is not { } conexao) return;
    if (!ConexaoJira.UrlValida(conexao.Url)) { MostrarResultado("Informe a URL do Jira.", Tema.Perigo); return; }
    var token = conexao.Token();
    if (token == null) { MostrarResultado("Token não configurado.", Tema.Perigo); return; }

    btnTestar.Enabled = false;
    MostrarResultado("Testando...", Tema.TextoSecundario);
    try
    {
      using var handler = new HttpClientHandler();
      if (!conexao.VerificarSsl) handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
      using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(conexao.TimeoutSegundos) };

      using var req = new HttpRequestMessage(HttpMethod.Get, $"{conexao.Url}/rest/api/2/myself");
      req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
      foreach (var (chave, valor) in conexao.Headers())
        req.Headers.TryAddWithoutValidation(chave, valor);

      using var resp = await http.SendAsync(req);
      var corpo = await resp.Content.ReadAsStringAsync();

      if (resp.IsSuccessStatusCode && !corpo.TrimStart().StartsWith('<'))
      {
        var nome = TentarLerNome(corpo);
        MostrarResultado(nome != null ? $"Conectado como {nome}." : "Conectado.", Tema.Sucesso);
      }
      else if (corpo.TrimStart().StartsWith('<'))
        MostrarResultado("O servidor respondeu com uma página HTML (provável bloqueio de firewall/WAF): confira a URL e os headers extras.", Tema.Perigo);
      else if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        MostrarResultado($"Credencial recusada ({(int)resp.StatusCode}): confira o token e as permissões.", Tema.Perigo);
      else if (resp.StatusCode == HttpStatusCode.NotFound)
        MostrarResultado("Endereço não encontrado (404): confira a URL do Jira.", Tema.Perigo);
      else
        MostrarResultado($"O Jira respondeu {(int)resp.StatusCode} {resp.ReasonPhrase}.", Tema.Perigo);
    }
    catch (TaskCanceledException)
    {
      MostrarResultado("Tempo esgotado ao conectar.", Tema.Perigo);
    }
    catch (HttpRequestException ex)
    {
      MostrarResultado($"Falha de conexão: {ex.Message}", Tema.Perigo);
    }
    finally
    {
      btnTestar.Enabled = true;
    }
  }

  private static string? TentarLerNome(string json)
  {
    try
    {
      using var doc = JsonDocument.Parse(json);
      return doc.RootElement.TryGetProperty("displayName", out var n) ? n.GetString() : null;
    }
    catch (JsonException)
    {
      return null;
    }
  }

  private void MostrarResultado(string texto, Color cor)
  {
    lblResultadoTeste.ForeColor = cor;
    lblResultadoTeste.Text = texto;
  }

  // ---------- Clientes e projetos ----------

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

  private void Executar(Action acao, string? clienteParaSelecionar = null, string? projetoParaSelecionar = null)
  {
    try
    {
      acao();
    }
    catch (ConfiguracaoCompartilhadaException ex)
    {
      MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    Recarregar(clienteParaSelecionar, projetoParaSelecionar);
  }

  private void NovoCliente()
  {
    var nome = EntradaTexto.Perguntar(this, "Novo cliente", "Nome do cliente:");
    if (nome == null) return;
    Cliente? criado = null;
    Executar(() => criado = CatalogoClientes.ObterOuCriarCliente(nome, Origem));
    if (criado != null) Recarregar(criado.Id);
  }

  private void NovoProjeto()
  {
    if (Selecao is not { } sel) return;
    var nome = EntradaTexto.Perguntar(this, "Novo projeto", "Nome do projeto:");
    if (nome == null) return;
    Projeto? criado = null;
    Executar(() => criado = CatalogoClientes.ObterOuCriarProjeto(sel.ClienteId, nome, Origem));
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
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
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
