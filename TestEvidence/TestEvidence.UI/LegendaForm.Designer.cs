#nullable disable
namespace TestEvidence.UI
{
  partial class LegendaForm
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
      this.pnlDireita = new System.Windows.Forms.Panel();
      this.txtLegenda = new AppsCm.Visual.CampoTexto();
      this.rotDica = new AppsCm.Visual.RotuloSecundario();
      this.pnlBotoes = new System.Windows.Forms.Panel();
      this.btnSalvar = new AppsCm.Visual.BotaoPrimario();
      this.btnDescartar = new AppsCm.Visual.BotaoPerigo();
      this.cboEtapa = new AppsCm.Visual.CampoCombo();
      this.picMiniatura = new System.Windows.Forms.PictureBox();
      this.pnlDireita.SuspendLayout();
      this.pnlBotoes.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.picMiniatura)).BeginInit();
      this.SuspendLayout();
      //
      // pnlDireita
      //
      this.pnlDireita.Controls.Add(this.txtLegenda);
      this.pnlDireita.Controls.Add(this.rotDica);
      this.pnlDireita.Controls.Add(this.pnlBotoes);
      this.pnlDireita.Controls.Add(this.cboEtapa);
      this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlDireita.Location = new System.Drawing.Point(220, 0);
      this.pnlDireita.Name = "pnlDireita";
      this.pnlDireita.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
      this.pnlDireita.Size = new System.Drawing.Size(420, 190);
      this.pnlDireita.TabIndex = 0;
      //
      // txtLegenda
      //
      this.txtLegenda.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtLegenda.Location = new System.Drawing.Point(12, 33);
      this.txtLegenda.Multiline = true;
      this.txtLegenda.Name = "txtLegenda";
      this.txtLegenda.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txtLegenda.Size = new System.Drawing.Size(408, 99);
      this.txtLegenda.TabIndex = 0;
      this.txtLegenda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtLegenda_KeyDown);
      //
      // rotDica
      //
      this.rotDica.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.rotDica.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.rotDica.Location = new System.Drawing.Point(12, 132);
      this.rotDica.Name = "rotDica";
      this.rotDica.Size = new System.Drawing.Size(408, 20);
      this.rotDica.TabIndex = 1;
      this.rotDica.Text = "Enter salva • Shift+Enter quebra linha • Esc salva sem legenda";
      //
      // pnlBotoes
      //
      this.pnlBotoes.Controls.Add(this.btnSalvar);
      this.pnlBotoes.Controls.Add(this.btnDescartar);
      this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlBotoes.Location = new System.Drawing.Point(12, 152);
      this.pnlBotoes.Name = "pnlBotoes";
      this.pnlBotoes.Size = new System.Drawing.Size(408, 34);
      this.pnlBotoes.TabIndex = 2;
      //
      // btnSalvar
      //
      this.btnSalvar.Dock = System.Windows.Forms.DockStyle.Right;
      this.btnSalvar.Location = new System.Drawing.Point(332, 0);
      this.btnSalvar.Margin = new System.Windows.Forms.Padding(0);
      this.btnSalvar.Name = "btnSalvar";
      this.btnSalvar.Size = new System.Drawing.Size(76, 34);
      this.btnSalvar.TabIndex = 0;
      this.btnSalvar.Text = "Salvar";
      this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
      //
      // btnDescartar
      //
      this.btnDescartar.Dock = System.Windows.Forms.DockStyle.Left;
      this.btnDescartar.Location = new System.Drawing.Point(0, 0);
      this.btnDescartar.Name = "btnDescartar";
      this.btnDescartar.Size = new System.Drawing.Size(84, 34);
      this.btnDescartar.TabIndex = 1;
      this.btnDescartar.Text = "Descartar";
      this.btnDescartar.Click += new System.EventHandler(this.btnDescartar_Click);
      //
      // cboEtapa
      //
      this.cboEtapa.Dock = System.Windows.Forms.DockStyle.Top;
      this.cboEtapa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cboEtapa.FormattingEnabled = true;
      this.cboEtapa.Location = new System.Drawing.Point(12, 4);
      this.cboEtapa.Name = "cboEtapa";
      this.cboEtapa.Size = new System.Drawing.Size(408, 29);
      this.cboEtapa.TabIndex = 3;
      //
      // picMiniatura
      //
      this.picMiniatura.Dock = System.Windows.Forms.DockStyle.Left;
      this.picMiniatura.Location = new System.Drawing.Point(0, 0);
      this.picMiniatura.Name = "picMiniatura";
      this.picMiniatura.Size = new System.Drawing.Size(220, 190);
      this.picMiniatura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
      this.picMiniatura.TabIndex = 1;
      this.picMiniatura.TabStop = false;
      //
      // LegendaForm
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.ClientSize = new System.Drawing.Size(640, 190);
      this.Controls.Add(this.pnlDireita);
      this.Controls.Add(this.picMiniatura);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
      this.Name = "LegendaForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
      this.Text = "Legenda da evidência";
      this.TopMost = true;
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LegendaForm_FormClosed);
      this.Shown += new System.EventHandler(this.LegendaForm_Shown);
      this.pnlDireita.ResumeLayout(false);
      this.pnlDireita.PerformLayout();
      this.pnlBotoes.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.picMiniatura)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlDireita;
    private AppsCm.Visual.CampoTexto txtLegenda;
    private AppsCm.Visual.RotuloSecundario rotDica;
    private System.Windows.Forms.Panel pnlBotoes;
    private AppsCm.Visual.BotaoPrimario btnSalvar;
    private AppsCm.Visual.BotaoPerigo btnDescartar;
    private AppsCm.Visual.CampoCombo cboEtapa;
    private System.Windows.Forms.PictureBox picMiniatura;
  }
}
