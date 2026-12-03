#nullable disable
namespace TestEvidence.UI
{
  partial class AjustarHorarioForm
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
      this.rotPrevia = new AppsCm.Visual.Rotulo();
      this.flpCampos = new System.Windows.Forms.FlowLayoutPanel();
      this.rotHoras = new AppsCm.Visual.Rotulo();
      this.numHoras = new System.Windows.Forms.NumericUpDown();
      this.rotMinutos = new AppsCm.Visual.Rotulo();
      this.numMinutos = new System.Windows.Forms.NumericUpDown();
      this.rotInstrucao = new AppsCm.Visual.Rotulo();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnAplicar = new AppsCm.Visual.BotaoPrimario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlConteudo.SuspendLayout();
      this.flpCampos.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numHoras)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numMinutos)).BeginInit();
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
      this.pnlCorpo.Size = new System.Drawing.Size(420, 148);
      this.pnlCorpo.TabIndex = 0;
      //
      // pnlConteudo
      //
      this.pnlConteudo.Controls.Add(this.rotPrevia);
      this.pnlConteudo.Controls.Add(this.flpCampos);
      this.pnlConteudo.Controls.Add(this.rotInstrucao);
      this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlConteudo.Location = new System.Drawing.Point(20, 16);
      this.pnlConteudo.Name = "pnlConteudo";
      this.pnlConteudo.Size = new System.Drawing.Size(380, 116);
      this.pnlConteudo.TabIndex = 0;
      //
      // rotPrevia
      //
      this.rotPrevia.Dock = System.Windows.Forms.DockStyle.Top;
      this.rotPrevia.Location = new System.Drawing.Point(0, 82);
      this.rotPrevia.Name = "rotPrevia";
      this.rotPrevia.Size = new System.Drawing.Size(380, 17);
      this.rotPrevia.TabIndex = 2;
      this.rotPrevia.Text = "Primeiro print:";
      //
      // flpCampos
      //
      this.flpCampos.Controls.Add(this.rotHoras);
      this.flpCampos.Controls.Add(this.numHoras);
      this.flpCampos.Controls.Add(this.rotMinutos);
      this.flpCampos.Controls.Add(this.numMinutos);
      this.flpCampos.Dock = System.Windows.Forms.DockStyle.Top;
      this.flpCampos.Location = new System.Drawing.Point(0, 44);
      this.flpCampos.Name = "flpCampos";
      this.flpCampos.Size = new System.Drawing.Size(380, 38);
      this.flpCampos.TabIndex = 1;
      this.flpCampos.WrapContents = false;
      //
      // rotHoras
      //
      this.rotHoras.Location = new System.Drawing.Point(3, 9);
      this.rotHoras.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
      this.rotHoras.Name = "rotHoras";
      this.rotHoras.Size = new System.Drawing.Size(41, 17);
      this.rotHoras.TabIndex = 0;
      this.rotHoras.Text = "Horas:";
      //
      // numHoras
      //
      this.numHoras.Location = new System.Drawing.Point(50, 3);
      this.numHoras.Maximum = new decimal(new int[] { 48, 0, 0, 0 });
      this.numHoras.Minimum = new decimal(new int[] { 48, 0, 0, -2147483648 });
      this.numHoras.Name = "numHoras";
      this.numHoras.Size = new System.Drawing.Size(70, 25);
      this.numHoras.TabIndex = 1;
      this.numHoras.ValueChanged += new System.EventHandler(this.num_ValueChanged);
      //
      // rotMinutos
      //
      this.rotMinutos.Location = new System.Drawing.Point(143, 9);
      this.rotMinutos.Margin = new System.Windows.Forms.Padding(20, 9, 3, 0);
      this.rotMinutos.Name = "rotMinutos";
      this.rotMinutos.Size = new System.Drawing.Size(56, 17);
      this.rotMinutos.TabIndex = 2;
      this.rotMinutos.Text = "Minutos:";
      //
      // numMinutos
      //
      this.numMinutos.Location = new System.Drawing.Point(205, 3);
      this.numMinutos.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
      this.numMinutos.Minimum = new decimal(new int[] { 59, 0, 0, -2147483648 });
      this.numMinutos.Name = "numMinutos";
      this.numMinutos.Size = new System.Drawing.Size(70, 25);
      this.numMinutos.TabIndex = 3;
      this.numMinutos.ValueChanged += new System.EventHandler(this.num_ValueChanged);
      //
      // rotInstrucao
      //
      this.rotInstrucao.AutoSize = false;
      this.rotInstrucao.Dock = System.Windows.Forms.DockStyle.Top;
      this.rotInstrucao.Location = new System.Drawing.Point(0, 0);
      this.rotInstrucao.Name = "rotInstrucao";
      this.rotInstrucao.Size = new System.Drawing.Size(380, 44);
      this.rotInstrucao.TabIndex = 0;
      this.rotInstrucao.Text = "Vale para todos os prints desta evidência, e também para o início e o fim. Valores negativos voltam o horário.";
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 148);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(420, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnAplicar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(207, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(193, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnAplicar
      //
      this.btnAplicar.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAplicar.Location = new System.Drawing.Point(115, 0);
      this.btnAplicar.Margin = new System.Windows.Forms.Padding(0);
      this.btnAplicar.Name = "btnAplicar";
      this.btnAplicar.Size = new System.Drawing.Size(78, 34);
      this.btnAplicar.TabIndex = 0;
      this.btnAplicar.Text = "Aplicar";
      //
      // btnCancelar
      //
      this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancelar.Location = new System.Drawing.Point(24, 0);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.Size = new System.Drawing.Size(91, 34);
      this.btnCancelar.TabIndex = 1;
      this.btnCancelar.Text = "Cancelar";
      //
      // AjustarHorarioForm
      //
      this.AcceptButton = this.btnAplicar;
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(420, 210);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "AjustarHorarioForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Ajustar horário";
      this.pnlCorpo.ResumeLayout(false);
      this.pnlConteudo.ResumeLayout(false);
      this.flpCampos.ResumeLayout(false);
      this.flpCampos.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numHoras)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numMinutos)).EndInit();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.flpBotoes.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private AppsCm.Visual.Rotulo rotInstrucao;
    private System.Windows.Forms.FlowLayoutPanel flpCampos;
    private AppsCm.Visual.Rotulo rotHoras;
    private System.Windows.Forms.NumericUpDown numHoras;
    private AppsCm.Visual.Rotulo rotMinutos;
    private System.Windows.Forms.NumericUpDown numMinutos;
    private AppsCm.Visual.Rotulo rotPrevia;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnAplicar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
