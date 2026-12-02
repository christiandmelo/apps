#nullable disable
namespace TestEvidence.UI
{
  partial class PromptForm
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
      txtValor = new AppsCm.Visual.CampoTexto();
      rotMensagem = new AppsCm.Visual.Rotulo();
      pnlRodape = new AppsCm.Visual.FaixaComBorda();
      flpBotoes = new FlowLayoutPanel();
      btnOk = new AppsCm.Visual.BotaoPrimario();
      btnCancelar = new AppsCm.Visual.BotaoSecundario();
      pnlCorpo.SuspendLayout();
      pnlConteudo.SuspendLayout();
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
      pnlCorpo.Size = new Size(380, 88);
      pnlCorpo.TabIndex = 0;
      // 
      // pnlConteudo
      // 
      pnlConteudo.Controls.Add(txtValor);
      pnlConteudo.Controls.Add(rotMensagem);
      pnlConteudo.Dock = DockStyle.Fill;
      pnlConteudo.Location = new Point(20, 16);
      pnlConteudo.Name = "pnlConteudo";
      pnlConteudo.Size = new Size(340, 56);
      pnlConteudo.TabIndex = 0;
      // 
      // txtValor
      // 
      txtValor.Dock = DockStyle.Top;
      txtValor.Location = new Point(0, 17);
      txtValor.Name = "txtValor";
      txtValor.Size = new Size(340, 28);
      txtValor.TabIndex = 0;
      // 
      // rotMensagem
      // 
      rotMensagem.Dock = DockStyle.Top;
      rotMensagem.Location = new Point(0, 0);
      rotMensagem.Name = "rotMensagem";
      rotMensagem.Size = new Size(0, 17);
      rotMensagem.TabIndex = 1;
      // 
      // pnlRodape
      // 
      pnlRodape.BordaEmCima = true;
      pnlRodape.Controls.Add(flpBotoes);
      pnlRodape.Dock = DockStyle.Bottom;
      pnlRodape.Location = new Point(0, 88);
      pnlRodape.Name = "pnlRodape";
      pnlRodape.Padding = new Padding(20, 14, 20, 0);
      pnlRodape.Size = new Size(380, 62);
      pnlRodape.TabIndex = 1;
      // 
      // flpBotoes
      // 
      flpBotoes.AutoSize = true;
      flpBotoes.Controls.Add(btnOk);
      flpBotoes.Controls.Add(btnCancelar);
      flpBotoes.Dock = DockStyle.Right;
      flpBotoes.FlowDirection = FlowDirection.RightToLeft;
      flpBotoes.Location = new Point(203, 14);
      flpBotoes.Name = "flpBotoes";
      flpBotoes.Size = new Size(157, 48);
      flpBotoes.TabIndex = 0;
      flpBotoes.WrapContents = false;
      // 
      // btnOk
      // 
      btnOk.DialogResult = DialogResult.OK;
      btnOk.Location = new Point(99, 0);
      btnOk.Margin = new Padding(0);
      btnOk.Name = "btnOk";
      btnOk.Size = new Size(58, 34);
      btnOk.TabIndex = 0;
      btnOk.Text = "OK";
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
      // PromptForm
      // 
      AcceptButton = btnOk;
      AutoScaleDimensions = new SizeF(96F, 96F);
      AutoScaleMode = AutoScaleMode.Dpi;
      CancelButton = btnCancelar;
      ClientSize = new Size(380, 150);
      Controls.Add(pnlCorpo);
      Controls.Add(pnlRodape);
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "PromptForm";
      ShowInTaskbar = false;
      StartPosition = FormStartPosition.CenterScreen;
      TopMost = true;
      pnlCorpo.ResumeLayout(false);
      pnlConteudo.ResumeLayout(false);
      pnlConteudo.PerformLayout();
      pnlRodape.ResumeLayout(false);
      pnlRodape.PerformLayout();
      flpBotoes.ResumeLayout(false);
      flpBotoes.PerformLayout();
      ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private AppsCm.Visual.CampoTexto txtValor;
    private AppsCm.Visual.Rotulo rotMensagem;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnOk;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
