#nullable disable
namespace TestEvidence.UI
{
  partial class DocumentoTarefaForm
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
      this.crtLista = new AppsCm.Visual.Cartao();
      this.lstCenarios = new AppsCm.Visual.ListaTema();
      this.colCenario = new System.Windows.Forms.ColumnHeader();
      this.colResultado = new System.Windows.Forms.ColumnHeader();
      this.colPrints = new System.Windows.Forms.ColumnHeader();
      this.colInicio = new System.Windows.Forms.ColumnHeader();
      this.flpLaterais = new System.Windows.Forms.FlowLayoutPanel();
      this.btnSubir = new AppsCm.Visual.BotaoSecundario();
      this.btnDescer = new AppsCm.Visual.BotaoSecundario();
      this.lblAviso = new System.Windows.Forms.Label();
      this.rotIntro = new AppsCm.Visual.RotuloSecundario();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnGerar = new AppsCm.Visual.BotaoPrimario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlConteudo.SuspendLayout();
      this.crtLista.SuspendLayout();
      this.flpLaterais.SuspendLayout();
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
      this.pnlCorpo.Size = new System.Drawing.Size(900, 438);
      this.pnlCorpo.TabIndex = 0;
      //
      // pnlConteudo
      //
      this.pnlConteudo.Controls.Add(this.crtLista);
      this.pnlConteudo.Controls.Add(this.flpLaterais);
      this.pnlConteudo.Controls.Add(this.lblAviso);
      this.pnlConteudo.Controls.Add(this.rotIntro);
      this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlConteudo.Location = new System.Drawing.Point(20, 16);
      this.pnlConteudo.Name = "pnlConteudo";
      this.pnlConteudo.Size = new System.Drawing.Size(860, 406);
      this.pnlConteudo.TabIndex = 0;
      //
      // crtLista
      //
      this.crtLista.Controls.Add(this.lstCenarios);
      this.crtLista.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtLista.Location = new System.Drawing.Point(0, 20);
      this.crtLista.Name = "crtLista";
      this.crtLista.Size = new System.Drawing.Size(732, 366);
      this.crtLista.TabIndex = 0;
      //
      // lstCenarios
      //
      this.lstCenarios.CheckBoxes = true;
      this.lstCenarios.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colCenario, this.colResultado, this.colPrints, this.colInicio });
      this.lstCenarios.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lstCenarios.FullRowSelect = true;
      this.lstCenarios.HideSelection = false;
      this.lstCenarios.Location = new System.Drawing.Point(1, 1);
      this.lstCenarios.MultiSelect = false;
      this.lstCenarios.Name = "lstCenarios";
      this.lstCenarios.Size = new System.Drawing.Size(730, 364);
      this.lstCenarios.TabIndex = 0;
      this.lstCenarios.UseCompatibleStateImageBehavior = false;
      this.lstCenarios.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lstCenarios_ItemCheck);
      this.lstCenarios.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lstCenarios_ItemChecked);
      this.lstCenarios.SelectedIndexChanged += new System.EventHandler(this.lstCenarios_SelectedIndexChanged);
      this.lstCenarios.Resize += new System.EventHandler(this.lstCenarios_Resize);
      //
      // colCenario
      //
      this.colCenario.Text = "Cenário";
      this.colCenario.Width = 400;
      //
      // colResultado
      //
      this.colResultado.Text = "Resultado";
      this.colResultado.Width = 165;
      //
      // colPrints
      //
      this.colPrints.Text = "Prints";
      this.colPrints.Width = 90;
      //
      // colInicio
      //
      this.colInicio.Text = "Início";
      this.colInicio.Width = 170;
      //
      // flpLaterais
      //
      this.flpLaterais.Controls.Add(this.btnSubir);
      this.flpLaterais.Controls.Add(this.btnDescer);
      this.flpLaterais.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpLaterais.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
      this.flpLaterais.Location = new System.Drawing.Point(732, 20);
      this.flpLaterais.Name = "flpLaterais";
      this.flpLaterais.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
      this.flpLaterais.Size = new System.Drawing.Size(128, 366);
      this.flpLaterais.TabIndex = 1;
      this.flpLaterais.WrapContents = false;
      //
      // btnSubir
      //
      this.btnSubir.AutoSize = false;
      this.btnSubir.Location = new System.Drawing.Point(12, 0);
      this.btnSubir.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
      this.btnSubir.MinimumSize = new System.Drawing.Size(0, 0);
      this.btnSubir.Name = "btnSubir";
      this.btnSubir.Size = new System.Drawing.Size(108, 34);
      this.btnSubir.TabIndex = 0;
      this.btnSubir.Text = "Subir";
      this.btnSubir.Click += new System.EventHandler(this.btnSubir_Click);
      //
      // btnDescer
      //
      this.btnDescer.AutoSize = false;
      this.btnDescer.Location = new System.Drawing.Point(12, 42);
      this.btnDescer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
      this.btnDescer.MinimumSize = new System.Drawing.Size(0, 0);
      this.btnDescer.Name = "btnDescer";
      this.btnDescer.Size = new System.Drawing.Size(108, 34);
      this.btnDescer.TabIndex = 1;
      this.btnDescer.Text = "Descer";
      this.btnDescer.Click += new System.EventHandler(this.btnDescer_Click);
      //
      // lblAviso
      //
      this.lblAviso.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
      this.lblAviso.Location = new System.Drawing.Point(0, 386);
      this.lblAviso.Name = "lblAviso";
      this.lblAviso.Size = new System.Drawing.Size(860, 20);
      this.lblAviso.TabIndex = 2;
      this.lblAviso.Text = "O cenário em captura não pode ser incluído: pause ou finalize a captura antes.";
      this.lblAviso.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
      //
      // rotIntro
      //
      this.rotIntro.Dock = System.Windows.Forms.DockStyle.Top;
      this.rotIntro.Location = new System.Drawing.Point(0, 0);
      this.rotIntro.Name = "rotIntro";
      this.rotIntro.Size = new System.Drawing.Size(860, 20);
      this.rotIntro.TabIndex = 3;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 438);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(900, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnGerar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(662, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(218, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnGerar
      //
      this.btnGerar.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnGerar.Location = new System.Drawing.Point(88, 0);
      this.btnGerar.Margin = new System.Windows.Forms.Padding(0);
      this.btnGerar.Name = "btnGerar";
      this.btnGerar.Size = new System.Drawing.Size(130, 34);
      this.btnGerar.TabIndex = 0;
      this.btnGerar.Text = "Gerar documento";
      //
      // btnCancelar
      //
      this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancelar.Location = new System.Drawing.Point(0, 0);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.Size = new System.Drawing.Size(80, 34);
      this.btnCancelar.TabIndex = 1;
      this.btnCancelar.Text = "Cancelar";
      //
      // DocumentoTarefaForm
      //
      this.AcceptButton = this.btnGerar;
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(900, 500);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "DocumentoTarefaForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Documento da tarefa";
      this.pnlCorpo.ResumeLayout(false);
      this.pnlConteudo.ResumeLayout(false);
      this.pnlConteudo.PerformLayout();
      this.crtLista.ResumeLayout(false);
      this.flpLaterais.ResumeLayout(false);
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private AppsCm.Visual.Cartao crtLista;
    private AppsCm.Visual.ListaTema lstCenarios;
    private System.Windows.Forms.ColumnHeader colCenario;
    private System.Windows.Forms.ColumnHeader colResultado;
    private System.Windows.Forms.ColumnHeader colPrints;
    private System.Windows.Forms.ColumnHeader colInicio;
    private System.Windows.Forms.FlowLayoutPanel flpLaterais;
    private AppsCm.Visual.BotaoSecundario btnSubir;
    private AppsCm.Visual.BotaoSecundario btnDescer;
    private System.Windows.Forms.Label lblAviso;
    private AppsCm.Visual.RotuloSecundario rotIntro;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnGerar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
