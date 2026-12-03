#nullable disable
namespace AppsCm.Compartilhado.UI
{
  partial class CatalogoClientesForm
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
      this.catalogo = new AppsCm.Compartilhado.UI.CatalogoClientesControl();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnFechar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlRodape.SuspendLayout();
      this.flpBotoes.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlCorpo
      //
      this.pnlCorpo.Controls.Add(this.catalogo);
      this.pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlCorpo.Location = new System.Drawing.Point(0, 0);
      this.pnlCorpo.Name = "pnlCorpo";
      this.pnlCorpo.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
      this.pnlCorpo.Size = new System.Drawing.Size(780, 478);
      this.pnlCorpo.TabIndex = 0;
      //
      // catalogo
      //
      this.catalogo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.catalogo.Location = new System.Drawing.Point(20, 16);
      this.catalogo.Name = "catalogo";
      this.catalogo.Padding = new System.Windows.Forms.Padding(8);
      this.catalogo.Size = new System.Drawing.Size(740, 446);
      this.catalogo.TabIndex = 0;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 478);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(780, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnFechar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(657, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(103, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnFechar
      //
      this.btnFechar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnFechar.Location = new System.Drawing.Point(3, 3);
      this.btnFechar.Name = "btnFechar";
      this.btnFechar.Size = new System.Drawing.Size(97, 34);
      this.btnFechar.TabIndex = 0;
      this.btnFechar.Text = "Fechar";
      //
      // CatalogoClientesForm
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnFechar;
      this.ClientSize = new System.Drawing.Size(780, 540);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "CatalogoClientesForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Clientes e projetos";
      this.pnlCorpo.ResumeLayout(false);
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private AppsCm.Compartilhado.UI.CatalogoClientesControl catalogo;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoSecundario btnFechar;
  }
}
