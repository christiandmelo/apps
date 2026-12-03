#nullable disable
namespace TestEvidence.UI
{
  partial class NovaSessaoForm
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
      this.cabecalho = new TestEvidence.UI.CabecalhoSessaoPanel();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnIniciar = new AppsCm.Visual.BotaoPrimario();
      this.btnSalvar = new AppsCm.Visual.BotaoSecundario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlConteudo.SuspendLayout();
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
      this.pnlCorpo.Size = new System.Drawing.Size(640, 480);
      this.pnlCorpo.TabIndex = 0;
      //
      // pnlConteudo
      //
      this.pnlConteudo.Controls.Add(this.cabecalho);
      this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlConteudo.Location = new System.Drawing.Point(20, 16);
      this.pnlConteudo.Name = "pnlConteudo";
      this.pnlConteudo.Size = new System.Drawing.Size(600, 448);
      this.pnlConteudo.TabIndex = 0;
      //
      // cabecalho
      //
      this.cabecalho.AutoSize = true;
      this.cabecalho.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.cabecalho.Dock = System.Windows.Forms.DockStyle.Top;
      this.cabecalho.Location = new System.Drawing.Point(0, 0);
      this.cabecalho.Name = "cabecalho";
      this.cabecalho.Size = new System.Drawing.Size(600, 448);
      this.cabecalho.TabIndex = 0;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 480);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(640, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnIniciar);
      this.flpBotoes.Controls.Add(this.btnSalvar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(364, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(256, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnIniciar
      //
      this.btnIniciar.Location = new System.Drawing.Point(168, 0);
      this.btnIniciar.Margin = new System.Windows.Forms.Padding(0);
      this.btnIniciar.Name = "btnIniciar";
      this.btnIniciar.Size = new System.Drawing.Size(88, 34);
      this.btnIniciar.TabIndex = 0;
      this.btnIniciar.Text = "Iniciar";
      this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
      //
      // btnSalvar
      //
      this.btnSalvar.Location = new System.Drawing.Point(89, 0);
      this.btnSalvar.Name = "btnSalvar";
      this.btnSalvar.Size = new System.Drawing.Size(76, 34);
      this.btnSalvar.TabIndex = 1;
      this.btnSalvar.Text = "Salvar";
      this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
      //
      // btnCancelar
      //
      this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancelar.Location = new System.Drawing.Point(3, 0);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.Size = new System.Drawing.Size(80, 34);
      this.btnCancelar.TabIndex = 2;
      this.btnCancelar.Text = "Cancelar";
      //
      // NovaSessaoForm
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(640, 542);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "NovaSessaoForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Nova evidência";
      this.pnlCorpo.ResumeLayout(false);
      this.pnlConteudo.ResumeLayout(false);
      this.pnlConteudo.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private TestEvidence.UI.CabecalhoSessaoPanel cabecalho;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnIniciar;
    private AppsCm.Visual.BotaoSecundario btnSalvar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
