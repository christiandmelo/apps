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
  private readonly ConexaoJira _jira = ConexaoJira.Carregar();
  private bool _tokenAlterado;

  public ConfiguracoesGeraisForm()
  {
    InitializeComponent();
    Tema.EstilizarCampo(numTimeout);   // não há controle do tema para o NumericUpDown
    // AcceptButton fica vazio de propósito (como no Tema.Dialogo original)
    AtualizarRodape();
    // o designer do Visual Studio instancia a tela: nada de ler arquivos nem assinar eventos estáticos nesse caso
    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

    CarregarJira();
  }

  // o rodapé acompanha a aba: "Salvar Jira" só faz sentido na aba Jira (o catálogo grava a cada ação)
  private void AtualizarRodape() => btnSalvar.Visible = abas.SelectedTab == tabJira;

  // ---------- eventos ----------

  private void btnSalvar_Click(object? sender, EventArgs e) => SalvarJira();
  private void abas_SelectedIndexChanged(object? sender, EventArgs e) => AtualizarRodape();
  private async void btnTestar_Click(object? sender, EventArgs e) => await TestarConexaoAsync();
  private void txtToken_TextChanged(object? sender, EventArgs e) => _tokenAlterado = true;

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
}
