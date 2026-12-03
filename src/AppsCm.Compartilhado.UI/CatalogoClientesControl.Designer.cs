#nullable disable
namespace AppsCm.Compartilhado.UI
{
  partial class CatalogoClientesControl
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

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.crtArvore = new AppsCm.Visual.Cartao();
      this.arvore = new System.Windows.Forms.TreeView();
      this.flpAcoesCliente = new System.Windows.Forms.FlowLayoutPanel();
      this.btnNovoCliente = new AppsCm.Visual.BotaoPrimario();
      this.btnNovoProjeto = new AppsCm.Visual.BotaoSecundario();
      this.btnRenomear = new AppsCm.Visual.BotaoSecundario();
      this.btnChaveJira = new AppsCm.Visual.BotaoSecundario();
      this.btnAlternarAtivo = new AppsCm.Visual.BotaoPerigo();
      this.pnlTopo = new System.Windows.Forms.Panel();
      this.txtFiltroCliente = new AppsCm.Visual.CampoTexto();
      this.chkMostrarInativos = new System.Windows.Forms.CheckBox();
      this.lblAvisoCatalogo = new System.Windows.Forms.Label();
      this.crtArvore.SuspendLayout();
      this.flpAcoesCliente.SuspendLayout();
      this.pnlTopo.SuspendLayout();
      this.SuspendLayout();
      //
      // crtArvore
      //
      this.crtArvore.Controls.Add(this.arvore);
      this.crtArvore.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtArvore.Location = new System.Drawing.Point(8, 48);
      this.crtArvore.Name = "crtArvore";
      this.crtArvore.Size = new System.Drawing.Size(716, 270);
      this.crtArvore.TabIndex = 0;
      //
      // arvore
      //
      this.arvore.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.arvore.Dock = System.Windows.Forms.DockStyle.Fill;
      this.arvore.HideSelection = false;
      this.arvore.ItemHeight = 26;
      this.arvore.Location = new System.Drawing.Point(1, 1);
      this.arvore.Name = "arvore";
      this.arvore.ShowLines = false;
      this.arvore.Size = new System.Drawing.Size(714, 268);
      this.arvore.TabIndex = 0;
      this.arvore.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.arvore_AfterSelect);
      //
      // flpAcoesCliente
      //
      this.flpAcoesCliente.AutoSize = true;
      this.flpAcoesCliente.Controls.Add(this.btnNovoCliente);
      this.flpAcoesCliente.Controls.Add(this.btnNovoProjeto);
      this.flpAcoesCliente.Controls.Add(this.btnRenomear);
      this.flpAcoesCliente.Controls.Add(this.btnChaveJira);
      this.flpAcoesCliente.Controls.Add(this.btnAlternarAtivo);
      this.flpAcoesCliente.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.flpAcoesCliente.Location = new System.Drawing.Point(8, 318);
      this.flpAcoesCliente.Name = "flpAcoesCliente";
      this.flpAcoesCliente.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
      this.flpAcoesCliente.Size = new System.Drawing.Size(716, 80);
      this.flpAcoesCliente.TabIndex = 1;
      //
      // btnNovoCliente
      //
      this.btnNovoCliente.Location = new System.Drawing.Point(0, 10);
      this.btnNovoCliente.Name = "btnNovoCliente";
      this.btnNovoCliente.Size = new System.Drawing.Size(120, 34);
      this.btnNovoCliente.TabIndex = 0;
      this.btnNovoCliente.Text = "Novo cliente";
      this.btnNovoCliente.Click += new System.EventHandler(this.btnNovoCliente_Click);
      //
      // btnNovoProjeto
      //
      this.btnNovoProjeto.Location = new System.Drawing.Point(128, 10);
      this.btnNovoProjeto.Name = "btnNovoProjeto";
      this.btnNovoProjeto.Size = new System.Drawing.Size(120, 34);
      this.btnNovoProjeto.TabIndex = 1;
      this.btnNovoProjeto.Text = "Novo projeto";
      this.btnNovoProjeto.Click += new System.EventHandler(this.btnNovoProjeto_Click);
      //
      // btnRenomear
      //
      this.btnRenomear.Location = new System.Drawing.Point(256, 10);
      this.btnRenomear.Name = "btnRenomear";
      this.btnRenomear.Size = new System.Drawing.Size(100, 34);
      this.btnRenomear.TabIndex = 2;
      this.btnRenomear.Text = "Renomear";
      this.btnRenomear.Click += new System.EventHandler(this.btnRenomear_Click);
      //
      // btnChaveJira
      //
      this.btnChaveJira.Location = new System.Drawing.Point(364, 10);
      this.btnChaveJira.Name = "btnChaveJira";
      this.btnChaveJira.Size = new System.Drawing.Size(120, 34);
      this.btnChaveJira.TabIndex = 3;
      this.btnChaveJira.Text = "Chave do Jira";
      this.btnChaveJira.Click += new System.EventHandler(this.btnChaveJira_Click);
      //
      // btnAlternarAtivo
      //
      this.btnAlternarAtivo.Location = new System.Drawing.Point(492, 10);
      this.btnAlternarAtivo.Name = "btnAlternarAtivo";
      this.btnAlternarAtivo.Size = new System.Drawing.Size(100, 34);
      this.btnAlternarAtivo.TabIndex = 4;
      this.btnAlternarAtivo.Text = "Desativar";
      this.btnAlternarAtivo.Click += new System.EventHandler(this.btnAlternarAtivo_Click);
      //
      // pnlTopo
      //
      this.pnlTopo.Controls.Add(this.txtFiltroCliente);
      this.pnlTopo.Controls.Add(this.chkMostrarInativos);
      this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlTopo.Location = new System.Drawing.Point(8, 8);
      this.pnlTopo.Name = "pnlTopo";
      this.pnlTopo.Size = new System.Drawing.Size(716, 40);
      this.pnlTopo.TabIndex = 2;
      //
      // txtFiltroCliente
      //
      this.txtFiltroCliente.Location = new System.Drawing.Point(0, 2);
      this.txtFiltroCliente.Name = "txtFiltroCliente";
      this.txtFiltroCliente.PlaceholderText = "Filtrar por cliente";
      this.txtFiltroCliente.Size = new System.Drawing.Size(260, 28);
      this.txtFiltroCliente.TabIndex = 0;
      this.txtFiltroCliente.TextChanged += new System.EventHandler(this.txtFiltroCliente_TextChanged);
      //
      // chkMostrarInativos
      //
      this.chkMostrarInativos.AutoSize = true;
      this.chkMostrarInativos.Location = new System.Drawing.Point(280, 6);
      this.chkMostrarInativos.Name = "chkMostrarInativos";
      this.chkMostrarInativos.Size = new System.Drawing.Size(122, 21);
      this.chkMostrarInativos.TabIndex = 1;
      this.chkMostrarInativos.Text = "Mostrar inativos";
      this.chkMostrarInativos.UseVisualStyleBackColor = true;
      this.chkMostrarInativos.CheckedChanged += new System.EventHandler(this.chkMostrarInativos_CheckedChanged);
      //
      // lblAvisoCatalogo
      //
      this.lblAvisoCatalogo.AutoSize = true;
      this.lblAvisoCatalogo.Dock = System.Windows.Forms.DockStyle.Top;
      this.lblAvisoCatalogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
      this.lblAvisoCatalogo.Location = new System.Drawing.Point(8, 8);
      this.lblAvisoCatalogo.MaximumSize = new System.Drawing.Size(700, 0);
      this.lblAvisoCatalogo.Name = "lblAvisoCatalogo";
      this.lblAvisoCatalogo.Size = new System.Drawing.Size(0, 17);
      this.lblAvisoCatalogo.TabIndex = 3;
      this.lblAvisoCatalogo.Visible = false;
      //
      // CatalogoClientesControl
      //
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
      this.Controls.Add(this.crtArvore);
      this.Controls.Add(this.flpAcoesCliente);
      this.Controls.Add(this.pnlTopo);
      this.Controls.Add(this.lblAvisoCatalogo);
      this.Name = "CatalogoClientesControl";
      this.Padding = new System.Windows.Forms.Padding(8);
      this.Size = new System.Drawing.Size(732, 406);
      this.crtArvore.ResumeLayout(false);
      this.flpAcoesCliente.ResumeLayout(false);
      this.pnlTopo.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private AppsCm.Visual.Cartao crtArvore;
    private System.Windows.Forms.TreeView arvore;
    private System.Windows.Forms.FlowLayoutPanel flpAcoesCliente;
    private AppsCm.Visual.BotaoPrimario btnNovoCliente;
    private AppsCm.Visual.BotaoSecundario btnNovoProjeto;
    private AppsCm.Visual.BotaoSecundario btnRenomear;
    private AppsCm.Visual.BotaoSecundario btnChaveJira;
    private AppsCm.Visual.BotaoPerigo btnAlternarAtivo;
    private System.Windows.Forms.Panel pnlTopo;
    private AppsCm.Visual.CampoTexto txtFiltroCliente;
    private System.Windows.Forms.CheckBox chkMostrarInativos;
    private System.Windows.Forms.Label lblAvisoCatalogo;
  }
}
