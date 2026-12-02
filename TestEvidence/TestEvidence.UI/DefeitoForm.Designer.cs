#nullable disable
namespace TestEvidence.UI
{
  partial class DefeitoForm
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
      tblCorpo = new TableLayoutPanel();
      pnlCabResumo = new Panel();
      rotResumo = new AppsCm.Visual.Rotulo();
      lblContador = new AppsCm.Visual.RotuloSecundario();
      pnlResumo = new Panel();
      txtResumo = new AppsCm.Visual.CampoTexto();
      pnlCabDescricao = new Panel();
      rotDescricao = new AppsCm.Visual.Rotulo();
      flpRestaurar = new FlowLayoutPanel();
      btnRestaurar = new AppsCm.Visual.BotaoSecundario();
      pnlDescricao = new Panel();
      txtDescricao = new AppsCm.Visual.CampoTexto();
      pnlCabPrints = new Panel();
      rotPrints = new AppsCm.Visual.Rotulo();
      flpMarcar = new FlowLayoutPanel();
      btnMarcar = new AppsCm.Visual.BotaoSecundario();
      btnDesmarcar = new AppsCm.Visual.BotaoSecundario();
      pnlPrints = new Panel();
      lstPrints = new ListView();
      pnlDocx = new Panel();
      chkDocx = new CheckBox();
      pnlStatus = new Panel();
      txtFalhas = new AppsCm.Visual.CampoTexto();
      flpResultado = new FlowLayoutPanel();
      lnkDefeito = new LinkLabel();
      btnCopiar = new AppsCm.Visual.BotaoSecundario();
      btnReenviar = new AppsCm.Visual.BotaoPrimario();
      lblStatus = new AppsCm.Visual.RotuloSecundario();
      pnlRodape = new AppsCm.Visual.FaixaComBorda();
      flpBotoes = new FlowLayoutPanel();
      btnCriar = new AppsCm.Visual.BotaoPrimario();
      btnFechar = new AppsCm.Visual.BotaoSecundario();
      pnlCorpo.SuspendLayout();
      tblCorpo.SuspendLayout();
      pnlCabResumo.SuspendLayout();
      pnlResumo.SuspendLayout();
      pnlCabDescricao.SuspendLayout();
      flpRestaurar.SuspendLayout();
      pnlDescricao.SuspendLayout();
      pnlCabPrints.SuspendLayout();
      flpMarcar.SuspendLayout();
      pnlPrints.SuspendLayout();
      pnlDocx.SuspendLayout();
      pnlStatus.SuspendLayout();
      flpResultado.SuspendLayout();
      pnlRodape.SuspendLayout();
      flpBotoes.SuspendLayout();
      SuspendLayout();
      // 
      // pnlCorpo
      // 
      pnlCorpo.Controls.Add(tblCorpo);
      pnlCorpo.Dock = DockStyle.Fill;
      pnlCorpo.Location = new Point(0, 0);
      pnlCorpo.Name = "pnlCorpo";
      pnlCorpo.Padding = new Padding(20, 16, 20, 16);
      pnlCorpo.Size = new Size(900, 578);
      pnlCorpo.TabIndex = 0;
      // 
      // tblCorpo
      // 
      tblCorpo.ColumnCount = 1;
      tblCorpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
      tblCorpo.Controls.Add(pnlCabResumo, 0, 0);
      tblCorpo.Controls.Add(pnlResumo, 0, 1);
      tblCorpo.Controls.Add(pnlCabDescricao, 0, 2);
      tblCorpo.Controls.Add(pnlDescricao, 0, 3);
      tblCorpo.Controls.Add(pnlCabPrints, 0, 4);
      tblCorpo.Controls.Add(pnlPrints, 0, 5);
      tblCorpo.Controls.Add(pnlDocx, 0, 6);
      tblCorpo.Controls.Add(pnlStatus, 0, 7);
      tblCorpo.Dock = DockStyle.Fill;
      tblCorpo.Location = new Point(20, 16);
      tblCorpo.Name = "tblCorpo";
      tblCorpo.RowCount = 8;
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
      tblCorpo.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
      tblCorpo.Size = new Size(860, 546);
      tblCorpo.TabIndex = 0;
      // 
      // pnlCabResumo
      // 
      pnlCabResumo.Controls.Add(rotResumo);
      pnlCabResumo.Controls.Add(lblContador);
      pnlCabResumo.Dock = DockStyle.Fill;
      pnlCabResumo.Location = new Point(0, 0);
      pnlCabResumo.Margin = new Padding(0);
      pnlCabResumo.Name = "pnlCabResumo";
      pnlCabResumo.Size = new Size(860, 28);
      pnlCabResumo.TabIndex = 0;
      // 
      // rotResumo
      // 
      rotResumo.AutoSize = false;
      rotResumo.Dock = DockStyle.Fill;
      rotResumo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
      rotResumo.Location = new Point(0, 0);
      rotResumo.Name = "rotResumo";
      rotResumo.Size = new Size(760, 28);
      rotResumo.TabIndex = 0;
      rotResumo.Text = "Resumo";
      rotResumo.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // lblContador
      // 
      lblContador.AutoSize = false;
      lblContador.Dock = DockStyle.Right;
      lblContador.Location = new Point(760, 0);
      lblContador.Name = "lblContador";
      lblContador.Size = new Size(100, 28);
      lblContador.TabIndex = 1;
      lblContador.TextAlign = ContentAlignment.MiddleRight;
      // 
      // pnlResumo
      // 
      pnlResumo.Controls.Add(txtResumo);
      pnlResumo.Dock = DockStyle.Fill;
      pnlResumo.Location = new Point(0, 28);
      pnlResumo.Margin = new Padding(0);
      pnlResumo.Name = "pnlResumo";
      pnlResumo.Size = new Size(860, 38);
      pnlResumo.TabIndex = 1;
      // 
      // txtResumo
      // 
      txtResumo.Dock = DockStyle.Fill;
      txtResumo.Location = new Point(0, 0);
      txtResumo.Name = "txtResumo";
      txtResumo.Size = new Size(860, 28);
      txtResumo.TabIndex = 0;
      txtResumo.TextChanged += txtResumo_TextChanged;
      // 
      // pnlCabDescricao
      // 
      pnlCabDescricao.Controls.Add(rotDescricao);
      pnlCabDescricao.Controls.Add(flpRestaurar);
      pnlCabDescricao.Dock = DockStyle.Fill;
      pnlCabDescricao.Location = new Point(0, 66);
      pnlCabDescricao.Margin = new Padding(0);
      pnlCabDescricao.Name = "pnlCabDescricao";
      pnlCabDescricao.Size = new Size(860, 40);
      pnlCabDescricao.TabIndex = 2;
      // 
      // rotDescricao
      // 
      rotDescricao.AutoSize = false;
      rotDescricao.Dock = DockStyle.Fill;
      rotDescricao.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
      rotDescricao.Location = new Point(0, 0);
      rotDescricao.Name = "rotDescricao";
      rotDescricao.Size = new Size(700, 40);
      rotDescricao.TabIndex = 0;
      rotDescricao.Text = "Descrição (wiki do Jira)";
      rotDescricao.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // flpRestaurar
      // 
      flpRestaurar.AutoSize = true;
      flpRestaurar.BackColor = Color.Transparent;
      flpRestaurar.Controls.Add(btnRestaurar);
      flpRestaurar.Dock = DockStyle.Right;
      flpRestaurar.Location = new Point(700, 0);
      flpRestaurar.Margin = new Padding(0);
      flpRestaurar.Name = "flpRestaurar";
      flpRestaurar.Size = new Size(160, 40);
      flpRestaurar.TabIndex = 1;
      flpRestaurar.WrapContents = false;
      // 
      // btnRestaurar
      // 
      btnRestaurar.Location = new Point(0, 0);
      btnRestaurar.Margin = new Padding(0);
      btnRestaurar.Name = "btnRestaurar";
      btnRestaurar.Size = new Size(160, 34);
      btnRestaurar.TabIndex = 0;
      btnRestaurar.Text = "Restaurar modelo";
      btnRestaurar.Click += btnRestaurar_Click;
      // 
      // pnlDescricao
      // 
      pnlDescricao.Controls.Add(txtDescricao);
      pnlDescricao.Dock = DockStyle.Fill;
      pnlDescricao.Location = new Point(0, 106);
      pnlDescricao.Margin = new Padding(0);
      pnlDescricao.Name = "pnlDescricao";
      pnlDescricao.Size = new Size(860, 114);
      pnlDescricao.TabIndex = 3;
      // 
      // txtDescricao
      // 
      txtDescricao.AcceptsReturn = true;
      txtDescricao.Dock = DockStyle.Fill;
      txtDescricao.Font = new Font("Consolas", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
      txtDescricao.Location = new Point(0, 0);
      txtDescricao.Multiline = true;
      txtDescricao.Name = "txtDescricao";
      txtDescricao.ScrollBars = ScrollBars.Vertical;
      txtDescricao.Size = new Size(860, 114);
      txtDescricao.TabIndex = 0;
      // 
      // pnlCabPrints
      // 
      pnlCabPrints.Controls.Add(rotPrints);
      pnlCabPrints.Controls.Add(flpMarcar);
      pnlCabPrints.Dock = DockStyle.Fill;
      pnlCabPrints.Location = new Point(0, 220);
      pnlCabPrints.Margin = new Padding(0);
      pnlCabPrints.Name = "pnlCabPrints";
      pnlCabPrints.Size = new Size(860, 40);
      pnlCabPrints.TabIndex = 4;
      // 
      // rotPrints
      // 
      rotPrints.AutoSize = false;
      rotPrints.Dock = DockStyle.Fill;
      rotPrints.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
      rotPrints.Location = new Point(0, 0);
      rotPrints.Name = "rotPrints";
      rotPrints.Size = new Size(562, 40);
      rotPrints.TabIndex = 0;
      rotPrints.Text = "Prints para anexar";
      rotPrints.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // flpMarcar
      // 
      flpMarcar.AutoSize = true;
      flpMarcar.BackColor = Color.Transparent;
      flpMarcar.Controls.Add(btnMarcar);
      flpMarcar.Controls.Add(btnDesmarcar);
      flpMarcar.Dock = DockStyle.Right;
      flpMarcar.Location = new Point(562, 0);
      flpMarcar.Margin = new Padding(0);
      flpMarcar.Name = "flpMarcar";
      flpMarcar.Size = new Size(298, 40);
      flpMarcar.TabIndex = 1;
      flpMarcar.WrapContents = false;
      // 
      // btnMarcar
      // 
      btnMarcar.Location = new Point(0, 0);
      btnMarcar.Name = "btnMarcar";
      btnMarcar.Size = new Size(130, 34);
      btnMarcar.TabIndex = 0;
      btnMarcar.Text = "Marcar todos";
      btnMarcar.Click += btnMarcar_Click;
      // 
      // btnDesmarcar
      // 
      btnDesmarcar.Location = new Point(138, 0);
      btnDesmarcar.Margin = new Padding(0);
      btnDesmarcar.Name = "btnDesmarcar";
      btnDesmarcar.Size = new Size(160, 34);
      btnDesmarcar.TabIndex = 1;
      btnDesmarcar.Text = "Desmarcar todos";
      btnDesmarcar.Click += btnDesmarcar_Click;
      // 
      // pnlPrints
      // 
      pnlPrints.Controls.Add(lstPrints);
      pnlPrints.Dock = DockStyle.Fill;
      pnlPrints.Location = new Point(0, 260);
      pnlPrints.Margin = new Padding(0);
      pnlPrints.Name = "pnlPrints";
      pnlPrints.Size = new Size(860, 140);
      pnlPrints.TabIndex = 5;
      // 
      // lstPrints
      // 
      lstPrints.BackColor = Color.White;
      lstPrints.BorderStyle = BorderStyle.FixedSingle;
      lstPrints.CheckBoxes = true;
      lstPrints.Dock = DockStyle.Fill;
      lstPrints.HideSelection = true;
      lstPrints.Location = new Point(0, 0);
      lstPrints.MultiSelect = false;
      lstPrints.Name = "lstPrints";
      lstPrints.ShowItemToolTips = true;
      lstPrints.Size = new Size(860, 140);
      lstPrints.TabIndex = 0;
      lstPrints.UseCompatibleStateImageBehavior = false;
      lstPrints.ItemChecked += lstPrints_ItemChecked;
      // 
      // pnlDocx
      // 
      pnlDocx.Controls.Add(chkDocx);
      pnlDocx.Dock = DockStyle.Fill;
      pnlDocx.Location = new Point(0, 400);
      pnlDocx.Margin = new Padding(0);
      pnlDocx.Name = "pnlDocx";
      pnlDocx.Size = new Size(860, 36);
      pnlDocx.TabIndex = 6;
      // 
      // chkDocx
      // 
      chkDocx.AutoSize = true;
      chkDocx.Location = new Point(0, 8);
      chkDocx.Name = "chkDocx";
      chkDocx.Size = new Size(185, 21);
      chkDocx.TabIndex = 0;
      chkDocx.Text = "Anexar o documento Word";
      chkDocx.UseVisualStyleBackColor = true;
      // 
      // pnlStatus
      // 
      pnlStatus.Controls.Add(txtFalhas);
      pnlStatus.Controls.Add(flpResultado);
      pnlStatus.Controls.Add(lblStatus);
      pnlStatus.Dock = DockStyle.Fill;
      pnlStatus.Location = new Point(0, 436);
      pnlStatus.Margin = new Padding(0);
      pnlStatus.Name = "pnlStatus";
      pnlStatus.Size = new Size(860, 110);
      pnlStatus.TabIndex = 7;
      // 
      // txtFalhas
      // 
      txtFalhas.Dock = DockStyle.Fill;
      txtFalhas.Location = new Point(0, 66);
      txtFalhas.Multiline = true;
      txtFalhas.Name = "txtFalhas";
      txtFalhas.ReadOnly = true;
      txtFalhas.ScrollBars = ScrollBars.Vertical;
      txtFalhas.Size = new Size(860, 44);
      txtFalhas.TabIndex = 0;
      txtFalhas.Visible = false;
      // 
      // flpResultado
      // 
      flpResultado.BackColor = Color.Transparent;
      flpResultado.Controls.Add(lnkDefeito);
      flpResultado.Controls.Add(btnCopiar);
      flpResultado.Controls.Add(btnReenviar);
      flpResultado.Dock = DockStyle.Top;
      flpResultado.Location = new Point(0, 24);
      flpResultado.Name = "flpResultado";
      flpResultado.Size = new Size(860, 42);
      flpResultado.TabIndex = 1;
      flpResultado.WrapContents = false;
      // 
      // lnkDefeito
      // 
      lnkDefeito.AutoSize = true;
      lnkDefeito.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lnkDefeito.Location = new Point(0, 8);
      lnkDefeito.Margin = new Padding(0, 8, 14, 0);
      lnkDefeito.Name = "lnkDefeito";
      lnkDefeito.Size = new Size(0, 17);
      lnkDefeito.TabIndex = 0;
      lnkDefeito.Visible = false;
      lnkDefeito.LinkClicked += lnkDefeito_LinkClicked;
      // 
      // btnCopiar
      // 
      btnCopiar.Location = new Point(14, 4);
      btnCopiar.Margin = new Padding(0, 4, 8, 0);
      btnCopiar.Name = "btnCopiar";
      btnCopiar.Size = new Size(120, 34);
      btnCopiar.TabIndex = 1;
      btnCopiar.Text = "Copiar chave";
      btnCopiar.Visible = false;
      btnCopiar.Click += btnCopiar_Click;
      // 
      // btnReenviar
      // 
      btnReenviar.Location = new Point(142, 4);
      btnReenviar.Margin = new Padding(0, 4, 0, 0);
      btnReenviar.Name = "btnReenviar";
      btnReenviar.Size = new Size(210, 34);
      btnReenviar.TabIndex = 2;
      btnReenviar.Text = "Reenviar anexos pendentes";
      btnReenviar.Visible = false;
      btnReenviar.Click += btnReenviar_Click;
      // 
      // lblStatus
      // 
      lblStatus.AutoSize = false;
      lblStatus.Dock = DockStyle.Top;
      lblStatus.Location = new Point(0, 0);
      lblStatus.Name = "lblStatus";
      lblStatus.Size = new Size(860, 24);
      lblStatus.TabIndex = 2;
      lblStatus.TextAlign = ContentAlignment.MiddleLeft;
      // 
      // pnlRodape
      // 
      pnlRodape.BordaEmCima = true;
      pnlRodape.Controls.Add(flpBotoes);
      pnlRodape.Dock = DockStyle.Bottom;
      pnlRodape.Location = new Point(0, 578);
      pnlRodape.Name = "pnlRodape";
      pnlRodape.Padding = new Padding(20, 14, 20, 0);
      pnlRodape.Size = new Size(900, 62);
      pnlRodape.TabIndex = 1;
      // 
      // flpBotoes
      // 
      flpBotoes.AutoSize = true;
      flpBotoes.Controls.Add(btnCriar);
      flpBotoes.Controls.Add(btnFechar);
      flpBotoes.Dock = DockStyle.Right;
      flpBotoes.FlowDirection = FlowDirection.RightToLeft;
      flpBotoes.Location = new Point(672, 14);
      flpBotoes.Name = "flpBotoes";
      flpBotoes.Size = new Size(208, 48);
      flpBotoes.TabIndex = 0;
      flpBotoes.WrapContents = false;
      // 
      // btnCriar
      // 
      btnCriar.Location = new Point(88, 0);
      btnCriar.Margin = new Padding(0);
      btnCriar.Name = "btnCriar";
      btnCriar.Size = new Size(120, 34);
      btnCriar.TabIndex = 0;
      btnCriar.Text = "Criar defeito";
      btnCriar.Click += btnCriar_Click;
      // 
      // btnFechar
      // 
      btnFechar.DialogResult = DialogResult.Cancel;
      btnFechar.Location = new Point(0, 0);
      btnFechar.Name = "btnFechar";
      btnFechar.Size = new Size(80, 34);
      btnFechar.TabIndex = 1;
      btnFechar.Text = "Fechar";
      btnFechar.Click += btnFechar_Click;
      // 
      // DefeitoForm
      // 
      AutoScaleDimensions = new SizeF(96F, 96F);
      AutoScaleMode = AutoScaleMode.Dpi;
      CancelButton = btnFechar;
      ClientSize = new Size(900, 640);
      Controls.Add(pnlCorpo);
      Controls.Add(pnlRodape);
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "DefeitoForm";
      ShowInTaskbar = false;
      StartPosition = FormStartPosition.CenterParent;
      Text = "Registrar defeito";
      FormClosing += DefeitoForm_FormClosing;
      FormClosed += DefeitoForm_FormClosed;
      pnlCorpo.ResumeLayout(false);
      tblCorpo.ResumeLayout(false);
      pnlCabResumo.ResumeLayout(false);
      pnlResumo.ResumeLayout(false);
      pnlResumo.PerformLayout();
      pnlCabDescricao.ResumeLayout(false);
      pnlCabDescricao.PerformLayout();
      flpRestaurar.ResumeLayout(false);
      flpRestaurar.PerformLayout();
      pnlDescricao.ResumeLayout(false);
      pnlDescricao.PerformLayout();
      pnlCabPrints.ResumeLayout(false);
      pnlCabPrints.PerformLayout();
      flpMarcar.ResumeLayout(false);
      flpMarcar.PerformLayout();
      pnlPrints.ResumeLayout(false);
      pnlDocx.ResumeLayout(false);
      pnlDocx.PerformLayout();
      pnlStatus.ResumeLayout(false);
      pnlStatus.PerformLayout();
      flpResultado.ResumeLayout(false);
      flpResultado.PerformLayout();
      pnlRodape.ResumeLayout(false);
      pnlRodape.PerformLayout();
      flpBotoes.ResumeLayout(false);
      flpBotoes.PerformLayout();
      ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.TableLayoutPanel tblCorpo;
    private System.Windows.Forms.Panel pnlCabResumo;
    private AppsCm.Visual.Rotulo rotResumo;
    private AppsCm.Visual.RotuloSecundario lblContador;
    private System.Windows.Forms.Panel pnlResumo;
    private AppsCm.Visual.CampoTexto txtResumo;
    private System.Windows.Forms.Panel pnlCabDescricao;
    private AppsCm.Visual.Rotulo rotDescricao;
    private System.Windows.Forms.FlowLayoutPanel flpRestaurar;
    private AppsCm.Visual.BotaoSecundario btnRestaurar;
    private System.Windows.Forms.Panel pnlDescricao;
    private AppsCm.Visual.CampoTexto txtDescricao;
    private System.Windows.Forms.Panel pnlCabPrints;
    private AppsCm.Visual.Rotulo rotPrints;
    private System.Windows.Forms.FlowLayoutPanel flpMarcar;
    private AppsCm.Visual.BotaoSecundario btnMarcar;
    private AppsCm.Visual.BotaoSecundario btnDesmarcar;
    private System.Windows.Forms.Panel pnlPrints;
    private System.Windows.Forms.ListView lstPrints;
    private System.Windows.Forms.Panel pnlDocx;
    private System.Windows.Forms.CheckBox chkDocx;
    private System.Windows.Forms.Panel pnlStatus;
    private AppsCm.Visual.CampoTexto txtFalhas;
    private System.Windows.Forms.FlowLayoutPanel flpResultado;
    private System.Windows.Forms.LinkLabel lnkDefeito;
    private AppsCm.Visual.BotaoSecundario btnCopiar;
    private AppsCm.Visual.BotaoPrimario btnReenviar;
    private AppsCm.Visual.RotuloSecundario lblStatus;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnCriar;
    private AppsCm.Visual.BotaoSecundario btnFechar;
  }
}
