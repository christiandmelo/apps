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
      this.pnlCorpo = new System.Windows.Forms.Panel();
      this.pnlConteudo = new System.Windows.Forms.Panel();
      this.tblCampos = new System.Windows.Forms.TableLayoutPanel();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.rotAtalhoEvidenciar = new AppsCm.Visual.Rotulo();
      this.txtAtalhoEvidenciar = new AppsCm.Visual.CampoTexto();
      this.btnTestarAtalhos = new AppsCm.Visual.BotaoSecundario();
      this.rotAtalhoRepetir = new AppsCm.Visual.Rotulo();
      this.txtAtalhoRepetir = new AppsCm.Visual.CampoTexto();
      this.rotPasta = new AppsCm.Visual.Rotulo();
      this.txtPasta = new AppsCm.Visual.CampoTexto();
      this.btnProcurarPasta = new AppsCm.Visual.BotaoSecundario();
      this.rotEtapas = new AppsCm.Visual.Rotulo();
      this.txtEtapas = new AppsCm.Visual.CampoTexto();
      this.chkLegenda = new System.Windows.Forms.CheckBox();
      this.chkMinimizar = new System.Windows.Forms.CheckBox();
      this.rotJira = new AppsCm.Visual.Rotulo();
      this.lblJira = new System.Windows.Forms.Label();
      this.lblTesteJira = new System.Windows.Forms.Label();
      this.btnTestarJira = new AppsCm.Visual.BotaoSecundario();
      this.chkPassos = new System.Windows.Forms.CheckBox();
      this.rotTipoDefeito = new AppsCm.Visual.Rotulo();
      this.cboTipoDefeito = new AppsCm.Visual.CampoCombo();
      this.btnBuscarTipos = new AppsCm.Visual.BotaoSecundario();
      this.rotLabelsDefeito = new AppsCm.Visual.Rotulo();
      this.txtLabelsDefeito = new AppsCm.Visual.CampoTexto();
      this.chkDocxDefeito = new System.Windows.Forms.CheckBox();
      this.rotCamposSalvos = new AppsCm.Visual.Rotulo();
      this.lblCamposSalvos = new System.Windows.Forms.Label();
      this.btnEsquecer = new AppsCm.Visual.BotaoSecundario();
      this.btnSalvar = new AppsCm.Visual.BotaoPrimario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlConteudo.SuspendLayout();
      this.tblCampos.SuspendLayout();
      this.pnlRodape.SuspendLayout();
      this.flpBotoes.SuspendLayout();
      this.SuspendLayout();
      // 
      // pnlCorpo
      // 
      this.pnlCorpo.Controls.Add(this.pnlConteudo);
      this.pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlCorpo.Location = new System.Drawing.Point(0, 0);
      this.pnlCorpo.Name = "pnlCorpo";
      this.pnlCorpo.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
      this.pnlCorpo.Size = new System.Drawing.Size(800, 558);
      this.pnlCorpo.TabIndex = 0;
      // 
      // pnlConteudo
      // 
      this.pnlConteudo.Controls.Add(this.tblCampos);
      this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlConteudo.Location = new System.Drawing.Point(20, 16);
      this.pnlConteudo.Name = "pnlConteudo";
      this.pnlConteudo.Size = new System.Drawing.Size(760, 526);
      this.pnlConteudo.TabIndex = 0;
      // 
      // tblCampos
      // 
      this.tblCampos.AutoSize = true;
      this.tblCampos.ColumnCount = 3;
      this.tblCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
      this.tblCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tblCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
      this.tblCampos.Controls.Add(this.rotAtalhoEvidenciar, 0, 0);
      this.tblCampos.Controls.Add(this.txtAtalhoEvidenciar, 1, 0);
      this.tblCampos.Controls.Add(this.btnTestarAtalhos, 2, 0);
      this.tblCampos.Controls.Add(this.rotAtalhoRepetir, 0, 1);
      this.tblCampos.Controls.Add(this.txtAtalhoRepetir, 1, 1);
      this.tblCampos.Controls.Add(this.rotPasta, 0, 2);
      this.tblCampos.Controls.Add(this.txtPasta, 1, 2);
      this.tblCampos.Controls.Add(this.btnProcurarPasta, 2, 2);
      this.tblCampos.Controls.Add(this.rotEtapas, 0, 3);
      this.tblCampos.Controls.Add(this.txtEtapas, 1, 3);
      this.tblCampos.Controls.Add(this.chkLegenda, 1, 4);
      this.tblCampos.Controls.Add(this.chkMinimizar, 1, 5);
      this.tblCampos.Controls.Add(this.rotJira, 0, 6);
      this.tblCampos.Controls.Add(this.lblJira, 1, 6);
      this.tblCampos.Controls.Add(this.lblTesteJira, 1, 7);
      this.tblCampos.Controls.Add(this.btnTestarJira, 2, 7);
      this.tblCampos.Controls.Add(this.chkPassos, 1, 8);
      this.tblCampos.Controls.Add(this.rotTipoDefeito, 0, 9);
      this.tblCampos.Controls.Add(this.cboTipoDefeito, 1, 9);
      this.tblCampos.Controls.Add(this.btnBuscarTipos, 2, 9);
      this.tblCampos.Controls.Add(this.rotLabelsDefeito, 0, 10);
      this.tblCampos.Controls.Add(this.txtLabelsDefeito, 1, 10);
      this.tblCampos.Controls.Add(this.chkDocxDefeito, 1, 11);
      this.tblCampos.Controls.Add(this.rotCamposSalvos, 0, 12);
      this.tblCampos.Controls.Add(this.lblCamposSalvos, 1, 12);
      this.tblCampos.Controls.Add(this.btnEsquecer, 2, 12);
      this.tblCampos.SetColumnSpan(this.chkLegenda, 2);
      this.tblCampos.SetColumnSpan(this.chkMinimizar, 2);
      this.tblCampos.SetColumnSpan(this.lblJira, 2);
      this.tblCampos.SetColumnSpan(this.chkPassos, 2);
      this.tblCampos.SetColumnSpan(this.chkDocxDefeito, 2);
      this.tblCampos.Dock = System.Windows.Forms.DockStyle.Top;
      this.tblCampos.Location = new System.Drawing.Point(0, 0);
      this.tblCampos.Name = "tblCampos";
      this.tblCampos.RowCount = 13;
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
      this.tblCampos.Size = new System.Drawing.Size(760, 520);
      this.tblCampos.TabIndex = 0;
      // 
      // rotAtalhoEvidenciar
      // 
      this.rotAtalhoEvidenciar.AutoSize = false;
      this.rotAtalhoEvidenciar.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotAtalhoEvidenciar.Location = new System.Drawing.Point(3, 0);
      this.rotAtalhoEvidenciar.Name = "rotAtalhoEvidenciar";
      this.rotAtalhoEvidenciar.Size = new System.Drawing.Size(184, 36);
      this.rotAtalhoEvidenciar.TabIndex = 0;
      this.rotAtalhoEvidenciar.Text = "Atalho evidenciar";
      this.rotAtalhoEvidenciar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // txtAtalhoEvidenciar
      // 
      this.txtAtalhoEvidenciar.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtAtalhoEvidenciar.Location = new System.Drawing.Point(193, 3);
      this.txtAtalhoEvidenciar.Name = "txtAtalhoEvidenciar";
      this.txtAtalhoEvidenciar.Size = new System.Drawing.Size(374, 30);
      this.txtAtalhoEvidenciar.TabIndex = 1;
      // 
      // btnTestarAtalhos
      // 
      this.btnTestarAtalhos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.btnTestarAtalhos.Location = new System.Drawing.Point(570, 0);
      this.btnTestarAtalhos.Name = "btnTestarAtalhos";
      this.btnTestarAtalhos.Size = new System.Drawing.Size(182, 36);
      this.btnTestarAtalhos.TabIndex = 2;
      this.btnTestarAtalhos.Text = "Testar";
      this.btnTestarAtalhos.Click += new System.EventHandler(this.btnTestarAtalhos_Click);
      // 
      // rotAtalhoRepetir
      // 
      this.rotAtalhoRepetir.AutoSize = false;
      this.rotAtalhoRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotAtalhoRepetir.Location = new System.Drawing.Point(3, 36);
      this.rotAtalhoRepetir.Name = "rotAtalhoRepetir";
      this.rotAtalhoRepetir.Size = new System.Drawing.Size(184, 36);
      this.rotAtalhoRepetir.TabIndex = 3;
      this.rotAtalhoRepetir.Text = "Atalho repetir região";
      this.rotAtalhoRepetir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // txtAtalhoRepetir
      // 
      this.txtAtalhoRepetir.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtAtalhoRepetir.Location = new System.Drawing.Point(193, 39);
      this.txtAtalhoRepetir.Name = "txtAtalhoRepetir";
      this.txtAtalhoRepetir.Size = new System.Drawing.Size(374, 30);
      this.txtAtalhoRepetir.TabIndex = 4;
      // 
      // rotPasta
      // 
      this.rotPasta.AutoSize = false;
      this.rotPasta.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotPasta.Location = new System.Drawing.Point(3, 72);
      this.rotPasta.Name = "rotPasta";
      this.rotPasta.Size = new System.Drawing.Size(184, 36);
      this.rotPasta.TabIndex = 5;
      this.rotPasta.Text = "Pasta dos documentos";
      this.rotPasta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // txtPasta
      // 
      this.txtPasta.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtPasta.Location = new System.Drawing.Point(193, 75);
      this.txtPasta.Name = "txtPasta";
      this.txtPasta.Size = new System.Drawing.Size(374, 30);
      this.txtPasta.TabIndex = 6;
      // 
      // btnProcurarPasta
      // 
      this.btnProcurarPasta.Dock = System.Windows.Forms.DockStyle.Fill;
      this.btnProcurarPasta.Location = new System.Drawing.Point(570, 72);
      this.btnProcurarPasta.Name = "btnProcurarPasta";
      this.btnProcurarPasta.Size = new System.Drawing.Size(182, 36);
      this.btnProcurarPasta.TabIndex = 7;
      this.btnProcurarPasta.Text = "...";
      this.btnProcurarPasta.Click += new System.EventHandler(this.btnProcurarPasta_Click);
      // 
      // rotEtapas
      // 
      this.rotEtapas.AutoSize = false;
      this.rotEtapas.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotEtapas.Location = new System.Drawing.Point(3, 108);
      this.rotEtapas.Name = "rotEtapas";
      this.rotEtapas.Size = new System.Drawing.Size(184, 88);
      this.rotEtapas.TabIndex = 8;
      this.rotEtapas.Text = "Etapas padrão (uma por linha)";
      this.rotEtapas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // txtEtapas
      // 
      this.txtEtapas.AcceptsReturn = true;
      this.txtEtapas.Multiline = true;
      this.txtEtapas.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtEtapas.Location = new System.Drawing.Point(193, 111);
      this.txtEtapas.Name = "txtEtapas";
      this.txtEtapas.Size = new System.Drawing.Size(374, 82);
      this.txtEtapas.TabIndex = 9;
      // 
      // chkLegenda
      // 
      this.chkLegenda.AutoSize = true;
      this.chkLegenda.Location = new System.Drawing.Point(193, 199);
      this.chkLegenda.MinimumSize = new System.Drawing.Size(0, 28);
      this.chkLegenda.Name = "chkLegenda";
      this.chkLegenda.Size = new System.Drawing.Size(280, 28);
      this.chkLegenda.TabIndex = 10;
      this.chkLegenda.Text = "Pedir legenda após cada captura";
      this.chkLegenda.UseVisualStyleBackColor = true;
      // 
      // chkMinimizar
      // 
      this.chkMinimizar.AutoSize = true;
      this.chkMinimizar.Location = new System.Drawing.Point(193, 235);
      this.chkMinimizar.MinimumSize = new System.Drawing.Size(0, 28);
      this.chkMinimizar.Name = "chkMinimizar";
      this.chkMinimizar.Size = new System.Drawing.Size(280, 28);
      this.chkMinimizar.TabIndex = 11;
      this.chkMinimizar.Text = "Minimizar o apps-cm ao iniciar uma evidência";
      this.chkMinimizar.UseVisualStyleBackColor = true;
      // 
      // rotJira
      // 
      this.rotJira.AutoSize = false;
      this.rotJira.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotJira.Location = new System.Drawing.Point(3, 268);
      this.rotJira.Name = "rotJira";
      this.rotJira.Size = new System.Drawing.Size(184, 36);
      this.rotJira.TabIndex = 12;
      this.rotJira.Text = "Jira";
      this.rotJira.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // lblJira
      // 
      this.lblJira.AutoSize = false;
      this.lblJira.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblJira.Location = new System.Drawing.Point(193, 268);
      this.lblJira.MinimumSize = new System.Drawing.Size(0, 28);
      this.lblJira.Name = "lblJira";
      this.lblJira.Size = new System.Drawing.Size(564, 36);
      this.lblJira.TabIndex = 13;
      this.lblJira.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // lblTesteJira
      // 
      this.lblTesteJira.AutoEllipsis = true;
      this.lblTesteJira.AutoSize = false;
      this.lblTesteJira.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblTesteJira.Location = new System.Drawing.Point(193, 304);
      this.lblTesteJira.MinimumSize = new System.Drawing.Size(0, 28);
      this.lblTesteJira.Name = "lblTesteJira";
      this.lblTesteJira.Size = new System.Drawing.Size(374, 36);
      this.lblTesteJira.TabIndex = 14;
      this.lblTesteJira.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // btnTestarJira
      // 
      this.btnTestarJira.Dock = System.Windows.Forms.DockStyle.Fill;
      this.btnTestarJira.Location = new System.Drawing.Point(570, 304);
      this.btnTestarJira.Name = "btnTestarJira";
      this.btnTestarJira.Size = new System.Drawing.Size(182, 36);
      this.btnTestarJira.TabIndex = 15;
      this.btnTestarJira.Text = "Testar conexão";
      this.btnTestarJira.Click += new System.EventHandler(this.btnTestarJira_Click);
      // 
      // chkPassos
      // 
      this.chkPassos.AutoSize = true;
      this.chkPassos.Location = new System.Drawing.Point(193, 343);
      this.chkPassos.MinimumSize = new System.Drawing.Size(0, 28);
      this.chkPassos.Name = "chkPassos";
      this.chkPassos.Size = new System.Drawing.Size(280, 28);
      this.chkPassos.TabIndex = 16;
      this.chkPassos.Text = "Usar passos do caso de teste como etapas";
      this.chkPassos.UseVisualStyleBackColor = true;
      // 
      // rotTipoDefeito
      // 
      this.rotTipoDefeito.AutoSize = false;
      this.rotTipoDefeito.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotTipoDefeito.Location = new System.Drawing.Point(3, 376);
      this.rotTipoDefeito.Name = "rotTipoDefeito";
      this.rotTipoDefeito.Size = new System.Drawing.Size(184, 36);
      this.rotTipoDefeito.TabIndex = 17;
      this.rotTipoDefeito.Text = "Tipo do defeito";
      this.rotTipoDefeito.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // cboTipoDefeito
      // 
      this.cboTipoDefeito.Dock = System.Windows.Forms.DockStyle.Fill;
      this.cboTipoDefeito.FormattingEnabled = true;
      this.cboTipoDefeito.Location = new System.Drawing.Point(193, 379);
      this.cboTipoDefeito.Name = "cboTipoDefeito";
      this.cboTipoDefeito.Size = new System.Drawing.Size(374, 29);
      this.cboTipoDefeito.TabIndex = 18;
      // 
      // btnBuscarTipos
      // 
      this.btnBuscarTipos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.btnBuscarTipos.Location = new System.Drawing.Point(570, 376);
      this.btnBuscarTipos.Name = "btnBuscarTipos";
      this.btnBuscarTipos.Size = new System.Drawing.Size(182, 36);
      this.btnBuscarTipos.TabIndex = 19;
      this.btnBuscarTipos.Text = "Buscar tipos";
      this.btnBuscarTipos.Click += new System.EventHandler(this.btnBuscarTipos_Click);
      // 
      // rotLabelsDefeito
      // 
      this.rotLabelsDefeito.AutoSize = false;
      this.rotLabelsDefeito.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotLabelsDefeito.Location = new System.Drawing.Point(3, 412);
      this.rotLabelsDefeito.Name = "rotLabelsDefeito";
      this.rotLabelsDefeito.Size = new System.Drawing.Size(184, 36);
      this.rotLabelsDefeito.TabIndex = 20;
      this.rotLabelsDefeito.Text = "Labels do defeito";
      this.rotLabelsDefeito.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // txtLabelsDefeito
      // 
      this.txtLabelsDefeito.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtLabelsDefeito.Location = new System.Drawing.Point(193, 415);
      this.txtLabelsDefeito.Name = "txtLabelsDefeito";
      this.txtLabelsDefeito.Size = new System.Drawing.Size(374, 30);
      this.txtLabelsDefeito.TabIndex = 21;
      // 
      // chkDocxDefeito
      // 
      this.chkDocxDefeito.AutoSize = true;
      this.chkDocxDefeito.Location = new System.Drawing.Point(193, 451);
      this.chkDocxDefeito.MinimumSize = new System.Drawing.Size(0, 28);
      this.chkDocxDefeito.Name = "chkDocxDefeito";
      this.chkDocxDefeito.Size = new System.Drawing.Size(280, 28);
      this.chkDocxDefeito.TabIndex = 22;
      this.chkDocxDefeito.Text = "Anexar o documento Word ao defeito";
      this.chkDocxDefeito.UseVisualStyleBackColor = true;
      // 
      // rotCamposSalvos
      // 
      this.rotCamposSalvos.AutoSize = false;
      this.rotCamposSalvos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotCamposSalvos.Location = new System.Drawing.Point(3, 484);
      this.rotCamposSalvos.Name = "rotCamposSalvos";
      this.rotCamposSalvos.Size = new System.Drawing.Size(184, 36);
      this.rotCamposSalvos.TabIndex = 23;
      this.rotCamposSalvos.Text = "Campos salvos";
      this.rotCamposSalvos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // lblCamposSalvos
      // 
      this.lblCamposSalvos.AutoEllipsis = true;
      this.lblCamposSalvos.AutoSize = false;
      this.lblCamposSalvos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblCamposSalvos.Location = new System.Drawing.Point(193, 484);
      this.lblCamposSalvos.MinimumSize = new System.Drawing.Size(0, 28);
      this.lblCamposSalvos.Name = "lblCamposSalvos";
      this.lblCamposSalvos.Size = new System.Drawing.Size(374, 36);
      this.lblCamposSalvos.TabIndex = 24;
      this.lblCamposSalvos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // btnEsquecer
      // 
      this.btnEsquecer.Dock = System.Windows.Forms.DockStyle.Fill;
      this.btnEsquecer.Location = new System.Drawing.Point(570, 484);
      this.btnEsquecer.Name = "btnEsquecer";
      this.btnEsquecer.Size = new System.Drawing.Size(182, 36);
      this.btnEsquecer.TabIndex = 25;
      this.btnEsquecer.Text = "Esquecer campos salvos";
      this.btnEsquecer.Click += new System.EventHandler(this.btnEsquecer_Click);
      // 
      // pnlRodape
      // 
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 558);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(800, 62);
      this.pnlRodape.TabIndex = 1;
      // 
      // flpBotoes
      // 
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnSalvar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(606, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(174, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      // 
      // btnSalvar
      // 
      this.btnSalvar.Location = new System.Drawing.Point(98, 0);
      this.btnSalvar.Margin = new System.Windows.Forms.Padding(0);
      this.btnSalvar.Name = "btnSalvar";
      this.btnSalvar.Size = new System.Drawing.Size(76, 34);
      this.btnSalvar.TabIndex = 0;
      this.btnSalvar.Text = "Salvar";
      this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
      // 
      // btnCancelar
      // 
      this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancelar.Location = new System.Drawing.Point(15, 0);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.Size = new System.Drawing.Size(75, 34);
      this.btnCancelar.TabIndex = 1;
      this.btnCancelar.Text = "Cancelar";
      // 
      // ConfigForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(800, 620);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "ConfigForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Configurações";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ConfigForm_FormClosed);
      this.flpBotoes.ResumeLayout(false);
      this.flpBotoes.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.tblCampos.ResumeLayout(false);
      this.tblCampos.PerformLayout();
      this.pnlConteudo.ResumeLayout(false);
      this.pnlConteudo.PerformLayout();
      this.pnlCorpo.ResumeLayout(false);
      this.ResumeLayout(false);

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
