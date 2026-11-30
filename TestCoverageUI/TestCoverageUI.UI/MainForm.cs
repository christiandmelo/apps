using System;
using System.IO;
using System.Windows.Forms;
using AppsCm.Visual;
using TestCoverageUI.Models;
using TestCoverageUI.Services;

namespace TestCoverageUI.UI
{
  public partial class MainForm : Form
  {
    private ProfilesConfig _profilesConfig = null!;
    private CoverageProfile? _selectedProfile;

    public MainForm()
    {
      InitializeComponent();
      AplicarTema();
      LoadConfig();
    }

    // o tema é aplicado aqui, e não no Designer, que o Visual Studio regrava
    private void AplicarTema()
    {
      Tema.Aplicar(this);
      Tema.EstilizarMenu(menuStrip);
      Tema.EstilizarAbas(tabControl);
      Tema.EstilizarCampo(comboProfiles);
      Tema.EstilizarCampo(txtBinPath);
      Tema.ComoPrimario(btnGerarRelatorio, tamanhoFixo: true);

      // combo, caminho e botão na mesma linha, com a mesma altura e espaçamento de 8 px
      var altura = Math.Max(comboProfiles.Height, 30);
      var topo = comboProfiles.Top;
      txtBinPath.AutoSize = false;
      txtBinPath.MinimumSize = Size.Empty;
      txtBinPath.SetBounds(comboProfiles.Right + 8, topo, 486, altura);
      btnGerarRelatorio.SetBounds(txtBinPath.Right + 8, topo, 150, altura);
    }

    private void LoadConfig()
    {
      ProfilesConfig.EnsureConfigExists();
      _profilesConfig = ProfilesConfig.Load();
      comboProfiles.Items.Clear();

      foreach (var name in _profilesConfig.GetProfileNames())
      {
        comboProfiles.Items.Add(name);
      }

      if (comboProfiles.Items.Count > 0)
        comboProfiles.SelectedIndex = 0;
    }

    private void AppendLog(string message, Color color)
    {
      // Thread-safe: redireciona para a UI Thread
      if (txtLog.InvokeRequired)
      {
        txtLog.Invoke(new Action(() => AppendLog(message, color)));
        return;
      }

      // Define posição para inserir texto colorido
      txtLog.SelectionStart = txtLog.TextLength;
      txtLog.SelectionLength = 0;

      // Cor customizada para esta mensagem
      txtLog.SelectionColor = color;

      // Garante quebra de linha automática se não existir
      if (!message.EndsWith(Environment.NewLine))
        message += Environment.NewLine;

      txtLog.AppendText(message);

      // Restaura cor padrão (branco)
      txtLog.SelectionColor = Color.White;

      // Auto-scroll para o final
      txtLog.ScrollToCaret();
    }

    private void ConfiguracoesMenuItem_Click(object sender, EventArgs e)
    {
      using (var configForm = new ConfigForm())
      {
        if (configForm.ShowDialog() == DialogResult.OK)
        {
          LoadConfig();
        }
      }
    }

    private void comboProfiles_SelectedIndexChanged(object sender, EventArgs e)
    {
      var profileName = comboProfiles.SelectedItem?.ToString();
      if (string.IsNullOrEmpty(profileName))
        return;

      _selectedProfile = _profilesConfig.GetProfile(profileName);
      if (_selectedProfile != null)
        txtBinPath.Text = _selectedProfile.BinPath;
    }

    private async void BtnGerarRelatorio_Click(object sender, EventArgs e)
    {
      if (_selectedProfile == null)
      {
        AppendLog("Nenhum perfil selecionado.", Color.Red);
        return;
      }

      // Limpar log e ir para aba de Log
      txtLog.Clear();
      tabControl.SelectedTab = tabLog;
      btnGerarRelatorio.Enabled = false;

      // Executa o serviço
      var service = new CoverageService(_selectedProfile, log =>
      {
        Color color = Color.White;

        if (log.Contains("Passed") || log.Contains("Successful") || log.Contains("Aprovado") || log.Contains("sucedida"))
          color = Color.Green;
        else if (log.Contains("Erro") || log.Contains("Falha") || log.Contains("error"))
          color = Color.Red;
        else if (log.Contains("Executando") || log.Contains("Gerando"))
          color = Color.Cyan;
        else if (log.Contains("..."))
          color = Color.Yellow;
        else if (log.Contains("Cannot"))
          color = Color.Orange;

          AppendLog(log, color);
      });

      string? reportPath = await service.GenerateCoverageAsync();

      btnGerarRelatorio.Enabled = true;

      if (!string.IsNullOrEmpty(reportPath) && File.Exists(reportPath))
      {
        await webViewRelatorio.EnsureCoreWebView2Async(null);
        // Navigate (ao contrário de atribuir Source) sempre recarrega, mesmo que a URI seja
        // igual à já carregada — necessário porque o relatório é sempre escrito no mesmo caminho
        webViewRelatorio.CoreWebView2.Navigate(new Uri(reportPath).AbsoluteUri);
        tabControl.SelectedTab = tabRelatorio;
      }
      else
      {
        tabControl.SelectedTab = tabLog;
        AppendLog("Falha ao gerar relatório.", Color.Red);
      }
    }

    private void menuEditarPerfil_Click(object sender, EventArgs e)
    {
      string? perfilSelecionado = comboProfiles.SelectedItem?.ToString();
      if (string.IsNullOrEmpty(perfilSelecionado))
      {
        MessageBox.Show("Selecione um perfil para editar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      using (var configForm = new ConfigForm(perfilSelecionado))
      {
        if (configForm.ShowDialog() == DialogResult.OK)
        {
          LoadConfig();
          comboProfiles.SelectedItem = perfilSelecionado; // mantém seleção
        }
      }
    }

    private void menuNovoPerfil_Click(object sender, EventArgs e)
    {
      using (var configForm = new ConfigForm()) // sem parâmetros → novo perfil
      {
        if (configForm.ShowDialog() == DialogResult.OK)
        {
          LoadConfig();
        }
      }
    }

    private void menuApagarDlls_Click(object sender, EventArgs e)
    {
      if (_selectedProfile == null)
      {
        MessageBox.Show("Nenhum perfil selecionado.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      try
      {
        var service = new DllCleanupService();
        service.ApagarDllsComFiltro(_selectedProfile.BinPath, _selectedProfile.PrefixDll, _selectedProfile.SuffixDll);

        MessageBox.Show("DLLs apagadas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Erro ao apagar DLLs: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

  }
}
