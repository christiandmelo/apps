#nullable disable
namespace TestEvidence.UI
{
  partial class CamposObrigatoriosForm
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
      this.flpCampos = new System.Windows.Forms.FlowLayoutPanel();
      this.rotIntro = new AppsCm.Visual.Rotulo();
      this.chkLembrar = new System.Windows.Forms.CheckBox();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnCriar = new AppsCm.Visual.BotaoPrimario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.flpCampos.SuspendLayout();
      this.pnlRodape.SuspendLayout();
      this.flpBotoes.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlCorpo
      //
      this.pnlCorpo.Controls.Add(this.flpCampos);
      this.pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlCorpo.Location = new System.Drawing.Point(0, 0);
      this.pnlCorpo.Name = "pnlCorpo";
      this.pnlCorpo.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
      this.pnlCorpo.Size = new System.Drawing.Size(620, 498);
      this.pnlCorpo.TabIndex = 0;
      //
      // flpCampos
      //
      this.flpCampos.AutoScroll = true;
      this.flpCampos.Controls.Add(this.rotIntro);
      this.flpCampos.Controls.Add(this.chkLembrar);
      this.flpCampos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.flpCampos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
      this.flpCampos.Location = new System.Drawing.Point(20, 16);
      this.flpCampos.Name = "flpCampos";
      this.flpCampos.Size = new System.Drawing.Size(580, 466);
      this.flpCampos.TabIndex = 0;
      this.flpCampos.WrapContents = false;
      //
      // rotIntro
      //
      this.rotIntro.AutoSize = true;
      this.rotIntro.Location = new System.Drawing.Point(0, 0);
      this.rotIntro.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
      this.rotIntro.MaximumSize = new System.Drawing.Size(540, 0);
      this.rotIntro.Name = "rotIntro";
      this.rotIntro.Size = new System.Drawing.Size(540, 34);
      this.rotIntro.TabIndex = 0;
      this.rotIntro.Text = "O Jira exige estes campos para criar o defeito no projeto. Confira ou informe os valores (só estes serão perguntados).";
      //
      // chkLembrar
      //
      this.chkLembrar.AutoSize = true;
      this.chkLembrar.Checked = true;
      this.chkLembrar.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkLembrar.Location = new System.Drawing.Point(0, 50);
      this.chkLembrar.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
      this.chkLembrar.Name = "chkLembrar";
      this.chkLembrar.Size = new System.Drawing.Size(300, 21);
      this.chkLembrar.TabIndex = 1;
      this.chkLembrar.Text = "Lembrar estes valores para o projeto";
      this.chkLembrar.UseVisualStyleBackColor = true;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 498);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(620, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnCriar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(400, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(200, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnCriar
      //
      this.btnCriar.Location = new System.Drawing.Point(80, 0);
      this.btnCriar.Margin = new System.Windows.Forms.Padding(0);
      this.btnCriar.Name = "btnCriar";
      this.btnCriar.Size = new System.Drawing.Size(120, 34);
      this.btnCriar.TabIndex = 0;
      this.btnCriar.Text = "Criar defeito";
      this.btnCriar.Click += new System.EventHandler(this.btnCriar_Click);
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
      // CamposObrigatoriosForm
      //
      this.AcceptButton = this.btnCriar;
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(620, 560);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "CamposObrigatoriosForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Campos obrigatórios do Jira";
      this.pnlCorpo.ResumeLayout(false);
      this.flpCampos.ResumeLayout(false);
      this.flpCampos.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.FlowLayoutPanel flpCampos;
    private AppsCm.Visual.Rotulo rotIntro;
    private System.Windows.Forms.CheckBox chkLembrar;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnCriar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
