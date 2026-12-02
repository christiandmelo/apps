#nullable disable
namespace TestEvidence.UI
{
  partial class ConfigForm
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      pnlCorpo = new Panel();
      pnlConteudo = new Panel();
      tblCampos = new TableLayoutPanel();
      rotAtalhoEvidenciar = new AppsCm.Visual.Rotulo();
      txtAtalhoEvidenciar = new AppsCm.Visual.CampoTexto();
      btnTestarAtalhos = new AppsCm.Visual.BotaoSecundario();
      rotAtalhoRepetir = new AppsCm.Visual.Rotulo();
      txtAtalhoRepetir = new AppsCm.Visual.CampoTexto();
      rotPasta = new AppsCm.Visual.Rotulo();
      txtPasta = new AppsCm.Visual.CampoTexto();
      btnProcurarPasta = new AppsCm.Visual.BotaoSecundario();
      rotEtapas = new AppsCm.Visual.Rotulo();
      txtEtapas = new AppsCm.Visual.CampoTexto();
      chkLegenda = new CheckBox();
      chkMinimizar = new CheckBox();
      rotJira = new AppsCm.Visual.Rotulo();
      lblJira = new Label();
      lblTesteJira = new Label();
      btnTestarJira = new AppsCm.Visual.BotaoSecundario();
      chkPassos = new CheckBox();
      rotTipoDefeito = new AppsCm.Visual.Rotulo();
      cboTipoDefeito = new AppsCm.Visual.CampoCombo();
      btnBuscarTipos = new AppsCm.Visual.BotaoSecundario();
      rotLabelsDefeito = new AppsCm.Visual.Rotulo();
      txtLabelsDefeito = new AppsCm.Visual.CampoTexto();
      chkDocxDefeito = new CheckBox();
      rotCamposSalvos = new AppsCm.Visual.Rotulo();
      lblCamposSalvos = new Label();
      btnEsquecer = new AppsCm.Visual.BotaoSecundario();
      pnlRodape = new AppsCm.Visual.FaixaComBorda();
      flpBotoes = new FlowLayoutPanel();
      btnSalvar = new AppsCm.Visual.BotaoPrimario();
      btnCancelar = new AppsCm.Visual.BotaoSecundario();
      pnlCorpo.SuspendLayout();
      pnlConteudo.SuspendLayout();
      tblCampos.SuspendLayout();
      pnlRodape.SuspendLayout();
      flpBotoes.SuspendLayout();
      SuspendLayout();
      // 
      // pnlCorpo
      // 
      pnlCorpo.Controls.Add(pnlConteudo);
      pnlCorpo.Dock = DockStyle.Fill;
      pnlCorpo.Location = new Point(0, 0);
      pnlCorpo.Name = "pnlCorpo";
      pnlCorpo.Padding = new Padding(20, 16, 20, 16);
      pnlCorpo.Size = new Size(800, 558);
      pnlCorpo.TabIndex = 0;
      // 
      // pnlConteudo
      // 
      pnlConteudo.Controls.Add(tblCampos);
      pnlConteudo.Dock = DockStyle.Fill;
      pnlConteudo.Location = new Point(20, 16);
      pnlConteudo.Name = "pnlConteudo";
      pnlConteudo.Size = new Size(760, 526);
      pnlConteudo.TabIndex = 0;
      // 
      // tblCampos
      // 
      tblCampos.AutoSize = true;
      tblCampos.ColumnCount = 3;
      tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
      tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
      tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
      tblCampos.Controls.Add(rotAtalhoEvidenciar, 0, 0);
      tblCampos.Controls.Add(txtAtalhoEvidenciar, 1, 0);
      tblCampos.Controls.Add(btnTestarAtalhos, 2, 0);
      tblCampos.Controls.Add(rotAtalhoRepetir, 0, 1);
      tblCampos.Controls.Add(txtAtalhoRepetir, 1, 1);
      tblCampos.Controls.Add(rotPasta, 0, 2);
      tblCampos.Controls.Add(txtPasta, 1, 2);
      tblCampos.Controls.Add(btnProcurarPasta, 2, 2);
      tblCampos.Controls.Add(rotEtapas, 0, 3);
      tblCampos.Controls.Add(txtEtapas, 1, 3);
      tblCampos.Controls.Add(chkLegenda, 1, 4);
      tblCampos.Controls.Add(chkMinimizar, 1, 5);
      tblCampos.Controls.Add(rotJira, 0, 6);
      tblCampos.Controls.Add(lblJira, 1, 6);
      tblCampos.Controls.Add(lblTesteJira, 1, 7);
      tblCampos.Controls.Add(btnTestarJira, 2, 7);
      tblCampos.Controls.Add(chkPassos, 1, 8);
      tblCampos.Controls.Add(rotTipoDefeito, 0, 9);
      tblCampos.Controls.Add(cboTipoDefeito, 1, 9);
      tblCampos.Controls.Add(btnBuscarTipos, 2, 9);
      tblCampos.Controls.Add(rotLabelsDefeito, 0, 10);
      tblCampos.Controls.Add(txtLabelsDefeito, 1, 10);
      tblCampos.Controls.Add(chkDocxDefeito, 1, 11);
      tblCampos.Controls.Add(rotCamposSalvos, 0, 12);
      tblCampos.Controls.Add(lblCamposSalvos, 1, 12);
      tblCampos.Controls.Add(btnEsquecer, 2, 12);
      tblCampos.Dock = DockStyle.Top;
      tblCampos.Location = new Point(0, 0);
      tblCampos.Name = "tblCampos";
      tblCampos.RowCount = 13;
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCampos.Size = new Size(760, 520);
      tblCampos.TabIndex = 0;
      // 
      // rotAtalhoEvidenciar
      // 
      rotAtalhoEvidenciar.AutoSize = false;
      rotAtalhoEvidenciar.Dock = DockStyle.Fill;
      rotAtalhoEvidenciar.Location = new Point(3, 0);
      rotAtalhoEvidenciar.Name = "rotAtalhoEvidenciar";
      rotAtalhoEvidenciar.Size = new Size(184, 36);
      rotAtalhoEvidenciar.TabIndex = 0;
      rotAtalhoEvidenciar.Text = "Atalho evidenciar";
      rotAtalhoEvidenciar.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // txtAtalhoEvidenciar
      // 
      txtAtalhoEvidenciar.Dock = DockStyle.Fill;
      txtAtalhoEvidenciar.Location = new Point(193, 3);
      txtAtalhoEvidenciar.Name = "txtAtalhoEvidenciar";
      txtAtalhoEvidenciar.Size = new Size(374, 28);
      txtAtalhoEvidenciar.TabIndex = 1;
      // 
      // btnTestarAtalhos
      // 
      btnTestarAtalhos.Dock = DockStyle.Fill;
      btnTestarAtalhos.Location = new Point(570, 0);
      btnTestarAtalhos.Name = "btnTestarAtalhos";
      btnTestarAtalhos.Size = new Size(182, 36);
      btnTestarAtalhos.TabIndex = 2;
      btnTestarAtalhos.Text = "Testar";
      btnTestarAtalhos.Click += btnTestarAtalhos_Click;
      // 
      // rotAtalhoRepetir
      // 
      rotAtalhoRepetir.AutoSize = false;
      rotAtalhoRepetir.Dock = DockStyle.Fill;
      rotAtalhoRepetir.Location = new Point(3, 36);
      rotAtalhoRepetir.Name = "rotAtalhoRepetir";
      rotAtalhoRepetir.Size = new Size(184, 36);
      rotAtalhoRepetir.TabIndex = 3;
      rotAtalhoRepetir.Text = "Atalho repetir região";
      rotAtalhoRepetir.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // txtAtalhoRepetir
      // 
      txtAtalhoRepetir.Dock = DockStyle.Fill;
      txtAtalhoRepetir.Location = new Point(193, 39);
      txtAtalhoRepetir.Name = "txtAtalhoRepetir";
      txtAtalhoRepetir.Size = new Size(374, 28);
      txtAtalhoRepetir.TabIndex = 4;
      // 
      // rotPasta
      // 
      rotPasta.AutoSize = false;
      rotPasta.Dock = DockStyle.Fill;
      rotPasta.Location = new Point(3, 72);
      rotPasta.Name = "rotPasta";
      rotPasta.Size = new Size(184, 36);
      rotPasta.TabIndex = 5;
      rotPasta.Text = "Pasta dos documentos";
      rotPasta.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // txtPasta
      // 
      txtPasta.Dock = DockStyle.Fill;
      txtPasta.Location = new Point(193, 75);
      txtPasta.Name = "txtPasta";
      txtPasta.Size = new Size(374, 28);
      txtPasta.TabIndex = 6;
      // 
      // btnProcurarPasta
      // 
      btnProcurarPasta.Dock = DockStyle.Fill;
      btnProcurarPasta.Location = new Point(570, 72);
      btnProcurarPasta.Name = "btnProcurarPasta";
      btnProcurarPasta.Size = new Size(182, 36);
      btnProcurarPasta.TabIndex = 7;
      btnProcurarPasta.Text = "...";
      btnProcurarPasta.Click += btnProcurarPasta_Click;
      // 
      // rotEtapas
      // 
      rotEtapas.AutoSize = false;
      rotEtapas.Dock = DockStyle.Fill;
      rotEtapas.Location = new Point(3, 108);
      rotEtapas.Name = "rotEtapas";
      rotEtapas.Size = new Size(184, 88);
      rotEtapas.TabIndex = 8;
      rotEtapas.Text = "Etapas padrão (uma por linha)";
      rotEtapas.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // txtEtapas
      // 
      txtEtapas.AcceptsReturn = true;
      txtEtapas.Dock = DockStyle.Fill;
      txtEtapas.Location = new Point(193, 111);
      txtEtapas.Multiline = true;
      txtEtapas.Name = "txtEtapas";
      txtEtapas.Size = new Size(374, 82);
      txtEtapas.TabIndex = 9;
      // 
      // chkLegenda
      // 
      chkLegenda.AutoSize = true;
      tblCampos.SetColumnSpan(chkLegenda, 2);
      chkLegenda.Location = new Point(193, 199);
      chkLegenda.MinimumSize = new Size(0, 28);
      chkLegenda.Name = "chkLegenda";
      chkLegenda.Size = new Size(221, 28);
      chkLegenda.TabIndex = 10;
      chkLegenda.Text = "Pedir legenda após cada captura";
      chkLegenda.UseVisualStyleBackColor = true;
      // 
      // chkMinimizar
      // 
      chkMinimizar.AutoSize = true;
      tblCampos.SetColumnSpan(chkMinimizar, 2);
      chkMinimizar.Location = new Point(193, 235);
      chkMinimizar.MinimumSize = new Size(0, 28);
      chkMinimizar.Name = "chkMinimizar";
      chkMinimizar.Size = new Size(295, 28);
      chkMinimizar.TabIndex = 11;
      chkMinimizar.Text = "Minimizar o apps-cm ao iniciar uma evidência";
      chkMinimizar.UseVisualStyleBackColor = true;
      // 
      // rotJira
      // 
      rotJira.AutoSize = false;
      rotJira.Dock = DockStyle.Fill;
      rotJira.Location = new Point(3, 268);
      rotJira.Name = "rotJira";
      rotJira.Size = new Size(184, 36);
      rotJira.TabIndex = 12;
      rotJira.Text = "Jira";
      rotJira.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // lblJira
      // 
      tblCampos.SetColumnSpan(lblJira, 2);
      lblJira.Dock = DockStyle.Fill;
      lblJira.Location = new Point(193, 268);
      lblJira.MinimumSize = new Size(0, 28);
      lblJira.Name = "lblJira";
      lblJira.Size = new Size(564, 36);
      lblJira.TabIndex = 13;
      lblJira.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // lblTesteJira
      // 
      lblTesteJira.AutoEllipsis = true;
      lblTesteJira.Dock = DockStyle.Fill;
      lblTesteJira.Location = new Point(193, 304);
      lblTesteJira.MinimumSize = new Size(0, 28);
      lblTesteJira.Name = "lblTesteJira";
      lblTesteJira.Size = new Size(374, 36);
      lblTesteJira.TabIndex = 14;
      lblTesteJira.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // btnTestarJira
      // 
      btnTestarJira.Dock = DockStyle.Fill;
      btnTestarJira.Location = new Point(570, 304);
      btnTestarJira.Name = "btnTestarJira";
      btnTestarJira.Size = new Size(182, 36);
      btnTestarJira.TabIndex = 15;
      btnTestarJira.Text = "Testar conexão";
      btnTestarJira.Click += btnTestarJira_Click;
      // 
      // chkPassos
      // 
      chkPassos.AutoSize = true;
      tblCampos.SetColumnSpan(chkPassos, 2);
      chkPassos.Location = new Point(193, 343);
      chkPassos.MinimumSize = new Size(0, 28);
      chkPassos.Name = "chkPassos";
      chkPassos.Size = new Size(281, 28);
      chkPassos.TabIndex = 16;
      chkPassos.Text = "Usar passos do caso de teste como etapas";
      chkPassos.UseVisualStyleBackColor = true;
      // 
      // rotTipoDefeito
      // 
      rotTipoDefeito.AutoSize = false;
      rotTipoDefeito.Dock = DockStyle.Fill;
      rotTipoDefeito.Location = new Point(3, 376);
      rotTipoDefeito.Name = "rotTipoDefeito";
      rotTipoDefeito.Size = new Size(184, 36);
      rotTipoDefeito.TabIndex = 17;
      rotTipoDefeito.Text = "Tipo do defeito";
      rotTipoDefeito.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // cboTipoDefeito
      // 
      cboTipoDefeito.Dock = DockStyle.Fill;
      cboTipoDefeito.FormattingEnabled = true;
      cboTipoDefeito.ItemHeight = 17;
      cboTipoDefeito.Location = new Point(193, 379);
      cboTipoDefeito.Name = "cboTipoDefeito";
      cboTipoDefeito.Size = new Size(374, 25);
      cboTipoDefeito.TabIndex = 18;
      // 
      // btnBuscarTipos
      // 
      btnBuscarTipos.Dock = DockStyle.Fill;
      btnBuscarTipos.Location = new Point(570, 376);
      btnBuscarTipos.Name = "btnBuscarTipos";
      btnBuscarTipos.Size = new Size(182, 36);
      btnBuscarTipos.TabIndex = 19;
      btnBuscarTipos.Text = "Buscar tipos";
      btnBuscarTipos.Click += btnBuscarTipos_Click;
      // 
      // rotLabelsDefeito
      // 
      rotLabelsDefeito.AutoSize = false;
      rotLabelsDefeito.Dock = DockStyle.Fill;
      rotLabelsDefeito.Location = new Point(3, 412);
      rotLabelsDefeito.Name = "rotLabelsDefeito";
      rotLabelsDefeito.Size = new Size(184, 36);
      rotLabelsDefeito.TabIndex = 20;
      rotLabelsDefeito.Text = "Labels do defeito";
      rotLabelsDefeito.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // txtLabelsDefeito
      // 
      txtLabelsDefeito.Dock = DockStyle.Fill;
      txtLabelsDefeito.Location = new Point(193, 415);
      txtLabelsDefeito.Name = "txtLabelsDefeito";
      txtLabelsDefeito.Size = new Size(374, 28);
      txtLabelsDefeito.TabIndex = 21;
      // 
      // chkDocxDefeito
      // 
      chkDocxDefeito.AutoSize = true;
      tblCampos.SetColumnSpan(chkDocxDefeito, 2);
      chkDocxDefeito.Location = new Point(193, 451);
      chkDocxDefeito.MinimumSize = new Size(0, 28);
      chkDocxDefeito.Name = "chkDocxDefeito";
      chkDocxDefeito.Size = new Size(249, 28);
      chkDocxDefeito.TabIndex = 22;
      chkDocxDefeito.Text = "Anexar o documento Word ao defeito";
      chkDocxDefeito.UseVisualStyleBackColor = true;
      // 
      // rotCamposSalvos
      // 
      rotCamposSalvos.AutoSize = false;
      rotCamposSalvos.Dock = DockStyle.Fill;
      rotCamposSalvos.Location = new Point(3, 484);
      rotCamposSalvos.Name = "rotCamposSalvos";
      rotCamposSalvos.Size = new Size(184, 36);
      rotCamposSalvos.TabIndex = 23;
      rotCamposSalvos.Text = "Campos salvos";
      rotCamposSalvos.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // lblCamposSalvos
      // 
      lblCamposSalvos.AutoEllipsis = true;
      lblCamposSalvos.Dock = DockStyle.Fill;
      lblCamposSalvos.Location = new Point(193, 484);
      lblCamposSalvos.MinimumSize = new Size(0, 28);
      lblCamposSalvos.Name = "lblCamposSalvos";
      lblCamposSalvos.Size = new Size(374, 36);
      lblCamposSalvos.TabIndex = 24;
      lblCamposSalvos.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // btnEsquecer
      // 
      btnEsquecer.Dock = DockStyle.Fill;
      btnEsquecer.Location = new Point(570, 484);
      btnEsquecer.Name = "btnEsquecer";
      btnEsquecer.Size = new Size(182, 36);
      btnEsquecer.TabIndex = 25;
      btnEsquecer.Text = "Esquecer campos salvos";
      btnEsquecer.Click += btnEsquecer_Click;
      // 
      // pnlRodape
      // 
      pnlRodape.BordaEmCima = true;
      pnlRodape.Controls.Add(flpBotoes);
      pnlRodape.Dock = DockStyle.Bottom;
      pnlRodape.Location = new Point(0, 558);
      pnlRodape.Name = "pnlRodape";
      pnlRodape.Padding = new Padding(20, 14, 20, 0);
      pnlRodape.Size = new Size(800, 62);
      pnlRodape.TabIndex = 1;
      // 
      // flpBotoes
      // 
      flpBotoes.AutoSize = true;
      flpBotoes.Controls.Add(btnSalvar);
      flpBotoes.Controls.Add(btnCancelar);
      flpBotoes.Dock = DockStyle.Right;
      flpBotoes.FlowDirection = FlowDirection.RightToLeft;
      flpBotoes.Location = new Point(605, 14);
      flpBotoes.Name = "flpBotoes";
      flpBotoes.Size = new Size(175, 48);
      flpBotoes.TabIndex = 0;
      flpBotoes.WrapContents = false;
      // 
      // btnSalvar
      // 
      btnSalvar.Location = new Point(99, 0);
      btnSalvar.Margin = new Padding(0);
      btnSalvar.Name = "btnSalvar";
      btnSalvar.Size = new Size(76, 34);
      btnSalvar.TabIndex = 0;
      btnSalvar.Text = "Salvar";
      btnSalvar.Click += btnSalvar_Click;
      // 
      // btnCancelar
      // 
      btnCancelar.DialogResult = DialogResult.Cancel;
      btnCancelar.Location = new Point(0, 0);
      btnCancelar.Name = "btnCancelar";
      btnCancelar.Size = new Size(91, 34);
      btnCancelar.TabIndex = 1;
      btnCancelar.Text = "Cancelar";
      // 
      // ConfigForm
      // 
      AutoScaleDimensions = new SizeF(96F, 96F);
      AutoScaleMode = AutoScaleMode.Dpi;
      CancelButton = btnCancelar;
      ClientSize = new Size(800, 620);
      Controls.Add(pnlCorpo);
      Controls.Add(pnlRodape);
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "ConfigForm";
      ShowInTaskbar = false;
      StartPosition = FormStartPosition.CenterParent;
      Text = "Configurações";
      FormClosed += ConfigForm_FormClosed;
      pnlCorpo.ResumeLayout(false);
      pnlConteudo.ResumeLayout(false);
      pnlConteudo.PerformLayout();
      tblCampos.ResumeLayout(false);
      tblCampos.PerformLayout();
      pnlRodape.ResumeLayout(false);
      pnlRodape.PerformLayout();
      flpBotoes.ResumeLayout(false);
      flpBotoes.PerformLayout();
      ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private System.Windows.Forms.TableLayoutPanel tblCampos;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.Rotulo rotAtalhoEvidenciar;
    private AppsCm.Visual.CampoTexto txtAtalhoEvidenciar;
    private AppsCm.Visual.BotaoSecundario btnTestarAtalhos;
    private AppsCm.Visual.Rotulo rotAtalhoRepetir;
    private AppsCm.Visual.CampoTexto txtAtalhoRepetir;
    private AppsCm.Visual.Rotulo rotPasta;
    private AppsCm.Visual.CampoTexto txtPasta;
    private AppsCm.Visual.BotaoSecundario btnProcurarPasta;
    private AppsCm.Visual.Rotulo rotEtapas;
    private AppsCm.Visual.CampoTexto txtEtapas;
    private System.Windows.Forms.CheckBox chkLegenda;
    private System.Windows.Forms.CheckBox chkMinimizar;
    private AppsCm.Visual.Rotulo rotJira;
    private System.Windows.Forms.Label lblJira;
    private System.Windows.Forms.Label lblTesteJira;
    private AppsCm.Visual.BotaoSecundario btnTestarJira;
    private System.Windows.Forms.CheckBox chkPassos;
    private AppsCm.Visual.Rotulo rotTipoDefeito;
    private AppsCm.Visual.CampoCombo cboTipoDefeito;
    private AppsCm.Visual.BotaoSecundario btnBuscarTipos;
    private AppsCm.Visual.Rotulo rotLabelsDefeito;
    private AppsCm.Visual.CampoTexto txtLabelsDefeito;
    private System.Windows.Forms.CheckBox chkDocxDefeito;
    private AppsCm.Visual.Rotulo rotCamposSalvos;
    private System.Windows.Forms.Label lblCamposSalvos;
    private AppsCm.Visual.BotaoSecundario btnEsquecer;
    private AppsCm.Visual.BotaoPrimario btnSalvar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
