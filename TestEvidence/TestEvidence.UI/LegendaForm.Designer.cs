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
      pnlDireita = new Panel();
      txtLegenda = new AppsCm.Visual.CampoTexto();
      rotDica = new AppsCm.Visual.RotuloSecundario();
      pnlBotoes = new Panel();
      btnSalvar = new AppsCm.Visual.BotaoPrimario();
      btnDescartar = new AppsCm.Visual.BotaoPerigo();
      cboEtapa = new AppsCm.Visual.CampoCombo();
      picMiniatura = new PictureBox();
      pnlDireita.SuspendLayout();
      pnlBotoes.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)picMiniatura).BeginInit();
      SuspendLayout();
      // 
      // pnlDireita
      // 
      pnlDireita.Controls.Add(txtLegenda);
      pnlDireita.Controls.Add(rotDica);
      pnlDireita.Controls.Add(pnlBotoes);
      pnlDireita.Controls.Add(cboEtapa);
      pnlDireita.Dock = DockStyle.Fill;
      pnlDireita.Location = new Point(220, 0);
      pnlDireita.Name = "pnlDireita";
      pnlDireita.Padding = new Padding(12, 4, 0, 4);
      pnlDireita.Size = new Size(420, 190);
      pnlDireita.TabIndex = 0;
      // 
      // txtLegenda
      // 
      txtLegenda.Dock = DockStyle.Fill;
      txtLegenda.Location = new Point(12, 29);
      txtLegenda.Multiline = true;
      txtLegenda.Name = "txtLegenda";
      txtLegenda.ScrollBars = ScrollBars.Vertical;
      txtLegenda.Size = new Size(408, 108);
      txtLegenda.TabIndex = 0;
      txtLegenda.KeyDown += txtLegenda_KeyDown;
      // 
      // rotDica
      // 
      rotDica.Dock = DockStyle.Bottom;
      rotDica.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
      rotDica.Location = new Point(12, 137);
      rotDica.Name = "rotDica";
      rotDica.Size = new Size(329, 15);
      rotDica.TabIndex = 1;
      rotDica.Text = "Enter salva • Shift+Enter quebra linha • Esc salva sem legenda";
      // 
      // pnlBotoes
      // 
      pnlBotoes.Controls.Add(btnSalvar);
      pnlBotoes.Controls.Add(btnDescartar);
      pnlBotoes.Dock = DockStyle.Bottom;
      pnlBotoes.Location = new Point(12, 152);
      pnlBotoes.Name = "pnlBotoes";
      pnlBotoes.Size = new Size(408, 34);
      pnlBotoes.TabIndex = 2;
      // 
      // btnSalvar
      // 
      btnSalvar.Dock = DockStyle.Right;
      btnSalvar.Location = new Point(332, 0);
      btnSalvar.Margin = new Padding(0);
      btnSalvar.Name = "btnSalvar";
      btnSalvar.Size = new Size(76, 34);
      btnSalvar.TabIndex = 0;
      btnSalvar.Text = "Salvar";
      btnSalvar.Click += btnSalvar_Click;
      // 
      // btnDescartar
      // 
      btnDescartar.Dock = DockStyle.Left;
      btnDescartar.Location = new Point(0, 0);
      btnDescartar.Name = "btnDescartar";
      btnDescartar.Size = new Size(97, 34);
      btnDescartar.TabIndex = 1;
      btnDescartar.Text = "Descartar";
      btnDescartar.Click += btnDescartar_Click;
      // 
      // cboEtapa
      // 
      cboEtapa.Dock = DockStyle.Top;
      cboEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
      cboEtapa.FormattingEnabled = true;
      cboEtapa.ItemHeight = 17;
      cboEtapa.Location = new Point(12, 4);
      cboEtapa.Name = "cboEtapa";
      cboEtapa.Size = new Size(408, 25);
      cboEtapa.TabIndex = 3;
      // 
      // picMiniatura
      // 
      picMiniatura.Dock = DockStyle.Left;
      picMiniatura.Location = new Point(0, 0);
      picMiniatura.Name = "picMiniatura";
      picMiniatura.Size = new Size(220, 190);
      picMiniatura.SizeMode = PictureBoxSizeMode.Zoom;
      picMiniatura.TabIndex = 1;
      picMiniatura.TabStop = false;
      // 
      // LegendaForm
      // 
      AutoScaleDimensions = new SizeF(96F, 96F);
      AutoScaleMode = AutoScaleMode.Dpi;
      ClientSize = new Size(640, 190);
      Controls.Add(pnlDireita);
      Controls.Add(picMiniatura);
      FormBorderStyle = FormBorderStyle.FixedToolWindow;
      Name = "LegendaForm";
      ShowInTaskbar = false;
      StartPosition = FormStartPosition.Manual;
      Text = "Legenda da evidência";
      TopMost = true;
      FormClosed += LegendaForm_FormClosed;
      Shown += LegendaForm_Shown;
      pnlDireita.ResumeLayout(false);
      pnlDireita.PerformLayout();
      pnlBotoes.ResumeLayout(false);
      pnlBotoes.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)picMiniatura).EndInit();
      ResumeLayout(false);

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
