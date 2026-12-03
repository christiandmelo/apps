#nullable disable
namespace TestEvidence.UI
{
  partial class RevisaoForm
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
      this.crtLista = new AppsCm.Visual.Cartao();
      this.flpEvidencias = new System.Windows.Forms.FlowLayoutPanel();
      this.pnlEsquerda = new System.Windows.Forms.Panel();
      this.grpObservacoes = new System.Windows.Forms.GroupBox();
      this.txtObservacoes = new System.Windows.Forms.TextBox();
      this.pnlEspacoBaixo = new System.Windows.Forms.Panel();
      this.grpResultado = new System.Windows.Forms.GroupBox();
      this.flpResultado = new System.Windows.Forms.FlowLayoutPanel();
      this.rbAprovado = new System.Windows.Forms.RadioButton();
      this.rbReprovado = new System.Windows.Forms.RadioButton();
      this.rbRessalvas = new System.Windows.Forms.RadioButton();
      this.pnlEspacoCima = new System.Windows.Forms.Panel();
      this.pnlTopoEsquerda = new System.Windows.Forms.Panel();
      this.cabecalho = new TestEvidence.UI.CabecalhoSessaoPanel();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoesEsquerda = new System.Windows.Forms.FlowLayoutPanel();
      this.btnVoltar = new AppsCm.Visual.BotaoSecundario();
      this.btnAtualizar = new AppsCm.Visual.BotaoSecundario();
      this.btnNovoCenario = new AppsCm.Visual.BotaoSecundario();
      this.btnDefeito = new AppsCm.Visual.BotaoSecundario();
      this.btnAjustarHorario = new AppsCm.Visual.BotaoSecundario();
      this.flpBotoesDireita = new System.Windows.Forms.FlowLayoutPanel();
      this.btnSalvar = new AppsCm.Visual.BotaoSecundario();
      this.btnGerar = new AppsCm.Visual.BotaoPrimario();
      this.pnlDireita.SuspendLayout();
      this.crtLista.SuspendLayout();
      this.pnlEsquerda.SuspendLayout();
      this.grpObservacoes.SuspendLayout();
      this.grpResultado.SuspendLayout();
      this.flpResultado.SuspendLayout();
      this.pnlTopoEsquerda.SuspendLayout();
      this.pnlRodape.SuspendLayout();
      this.flpBotoesEsquerda.SuspendLayout();
      this.flpBotoesDireita.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlDireita
      //
      this.pnlDireita.Controls.Add(this.crtLista);
      this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlDireita.Location = new System.Drawing.Point(880, 0);
      this.pnlDireita.Name = "pnlDireita";
      this.pnlDireita.Padding = new System.Windows.Forms.Padding(8, 16, 20, 16);
      this.pnlDireita.Size = new System.Drawing.Size(680, 738);
      this.pnlDireita.TabIndex = 0;
      //
      // crtLista
      //
      this.crtLista.Controls.Add(this.flpEvidencias);
      this.crtLista.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtLista.Location = new System.Drawing.Point(8, 16);
      this.crtLista.Name = "crtLista";
      this.crtLista.Size = new System.Drawing.Size(652, 706);
      this.crtLista.TabIndex = 0;
      //
      // flpEvidencias
      //
      this.flpEvidencias.AutoScroll = true;
      this.flpEvidencias.BackColor = System.Drawing.Color.White;
      this.flpEvidencias.Dock = System.Windows.Forms.DockStyle.Fill;
      this.flpEvidencias.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
      this.flpEvidencias.Location = new System.Drawing.Point(1, 1);
      this.flpEvidencias.Name = "flpEvidencias";
      this.flpEvidencias.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
      this.flpEvidencias.Size = new System.Drawing.Size(650, 704);
      this.flpEvidencias.TabIndex = 0;
      this.flpEvidencias.WrapContents = false;
      this.flpEvidencias.SizeChanged += new System.EventHandler(this.flpEvidencias_SizeChanged);
      //
      // pnlEsquerda
      //
      this.pnlEsquerda.AutoScroll = true;
      this.pnlEsquerda.Controls.Add(this.grpObservacoes);
      this.pnlEsquerda.Controls.Add(this.pnlEspacoBaixo);
      this.pnlEsquerda.Controls.Add(this.grpResultado);
      this.pnlEsquerda.Controls.Add(this.pnlEspacoCima);
      this.pnlEsquerda.Controls.Add(this.pnlTopoEsquerda);
      this.pnlEsquerda.Dock = System.Windows.Forms.DockStyle.Left;
      this.pnlEsquerda.Location = new System.Drawing.Point(0, 0);
      this.pnlEsquerda.Name = "pnlEsquerda";
      this.pnlEsquerda.Padding = new System.Windows.Forms.Padding(20, 16, 8, 16);
      this.pnlEsquerda.Size = new System.Drawing.Size(880, 738);
      this.pnlEsquerda.TabIndex = 1;
      //
      // grpObservacoes
      //
      this.grpObservacoes.Controls.Add(this.txtObservacoes);
      this.grpObservacoes.Dock = System.Windows.Forms.DockStyle.Fill;
      this.grpObservacoes.Location = new System.Drawing.Point(20, 602);
      this.grpObservacoes.Name = "grpObservacoes";
      this.grpObservacoes.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
      this.grpObservacoes.Size = new System.Drawing.Size(852, 120);
      this.grpObservacoes.TabIndex = 0;
      this.grpObservacoes.TabStop = false;
      this.grpObservacoes.Text = "Observações";
      //
      // txtObservacoes
      //
      this.txtObservacoes.AcceptsReturn = true;
      this.txtObservacoes.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtObservacoes.Location = new System.Drawing.Point(10, 22);
      this.txtObservacoes.Multiline = true;
      this.txtObservacoes.Name = "txtObservacoes";
      this.txtObservacoes.Size = new System.Drawing.Size(832, 88);
      this.txtObservacoes.TabIndex = 0;
      //
      // pnlEspacoBaixo
      //
      this.pnlEspacoBaixo.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlEspacoBaixo.Location = new System.Drawing.Point(20, 590);
      this.pnlEspacoBaixo.Name = "pnlEspacoBaixo";
      this.pnlEspacoBaixo.Size = new System.Drawing.Size(852, 12);
      this.pnlEspacoBaixo.TabIndex = 1;
      //
      // grpResultado
      //
      this.grpResultado.Controls.Add(this.flpResultado);
      this.grpResultado.Dock = System.Windows.Forms.DockStyle.Top;
      this.grpResultado.Location = new System.Drawing.Point(20, 528);
      this.grpResultado.Name = "grpResultado";
      this.grpResultado.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
      this.grpResultado.Size = new System.Drawing.Size(852, 62);
      this.grpResultado.TabIndex = 2;
      this.grpResultado.TabStop = false;
      this.grpResultado.Text = "Resultado";
      //
      // flpResultado
      //
      this.flpResultado.Controls.Add(this.rbAprovado);
      this.flpResultado.Controls.Add(this.rbReprovado);
      this.flpResultado.Controls.Add(this.rbRessalvas);
      this.flpResultado.Dock = System.Windows.Forms.DockStyle.Fill;
      this.flpResultado.Location = new System.Drawing.Point(8, 20);
      this.flpResultado.Name = "flpResultado";
      this.flpResultado.Padding = new System.Windows.Forms.Padding(4, 2, 0, 0);
      this.flpResultado.Size = new System.Drawing.Size(836, 34);
      this.flpResultado.TabIndex = 0;
      this.flpResultado.WrapContents = false;
      //
      // rbAprovado
      //
      this.rbAprovado.AutoSize = true;
      this.rbAprovado.Location = new System.Drawing.Point(4, 5);
      this.rbAprovado.Margin = new System.Windows.Forms.Padding(0, 3, 18, 3);
      this.rbAprovado.Name = "rbAprovado";
      this.rbAprovado.Size = new System.Drawing.Size(77, 24);
      this.rbAprovado.TabIndex = 0;
      this.rbAprovado.Text = "Aprovado";
      //
      // rbReprovado
      //
      this.rbReprovado.AutoSize = true;
      this.rbReprovado.Location = new System.Drawing.Point(99, 5);
      this.rbReprovado.Margin = new System.Windows.Forms.Padding(0, 3, 18, 3);
      this.rbReprovado.Name = "rbReprovado";
      this.rbReprovado.Size = new System.Drawing.Size(85, 24);
      this.rbReprovado.TabIndex = 1;
      this.rbReprovado.Text = "Reprovado";
      //
      // rbRessalvas
      //
      this.rbRessalvas.AutoSize = true;
      this.rbRessalvas.Location = new System.Drawing.Point(202, 5);
      this.rbRessalvas.Margin = new System.Windows.Forms.Padding(0, 3, 18, 3);
      this.rbRessalvas.Name = "rbRessalvas";
      this.rbRessalvas.Size = new System.Drawing.Size(108, 24);
      this.rbRessalvas.TabIndex = 2;
      this.rbRessalvas.Text = "Com ressalvas";
      //
      // pnlEspacoCima
      //
      this.pnlEspacoCima.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlEspacoCima.Location = new System.Drawing.Point(20, 516);
      this.pnlEspacoCima.Name = "pnlEspacoCima";
      this.pnlEspacoCima.Size = new System.Drawing.Size(852, 12);
      this.pnlEspacoCima.TabIndex = 3;
      //
      // pnlTopoEsquerda
      //
      this.pnlTopoEsquerda.AutoSize = true;
      this.pnlTopoEsquerda.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.pnlTopoEsquerda.Controls.Add(this.cabecalho);
      this.pnlTopoEsquerda.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlTopoEsquerda.Location = new System.Drawing.Point(20, 16);
      this.pnlTopoEsquerda.Name = "pnlTopoEsquerda";
      this.pnlTopoEsquerda.Size = new System.Drawing.Size(852, 500);
      this.pnlTopoEsquerda.TabIndex = 4;
      //
      // cabecalho
      //
      this.cabecalho.AutoSize = true;
      this.cabecalho.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.cabecalho.Dock = System.Windows.Forms.DockStyle.Top;
      this.cabecalho.Location = new System.Drawing.Point(0, 0);
      this.cabecalho.Name = "cabecalho";
      this.cabecalho.Size = new System.Drawing.Size(852, 500);
      this.cabecalho.TabIndex = 0;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoesEsquerda);
      this.pnlRodape.Controls.Add(this.flpBotoesDireita);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 738);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(1560, 62);
      this.pnlRodape.TabIndex = 2;
      //
      // flpBotoesEsquerda
      //
      this.flpBotoesEsquerda.Controls.Add(this.btnVoltar);
      this.flpBotoesEsquerda.Controls.Add(this.btnAtualizar);
      this.flpBotoesEsquerda.Controls.Add(this.btnNovoCenario);
      this.flpBotoesEsquerda.Controls.Add(this.btnDefeito);
      this.flpBotoesEsquerda.Controls.Add(this.btnAjustarHorario);
      this.flpBotoesEsquerda.Dock = System.Windows.Forms.DockStyle.Fill;
      this.flpBotoesEsquerda.Location = new System.Drawing.Point(20, 14);
      this.flpBotoesEsquerda.Name = "flpBotoesEsquerda";
      this.flpBotoesEsquerda.Size = new System.Drawing.Size(1312, 48);
      this.flpBotoesEsquerda.TabIndex = 0;
      this.flpBotoesEsquerda.WrapContents = false;
      //
      // btnVoltar
      //
      this.btnVoltar.Location = new System.Drawing.Point(3, 3);
      this.btnVoltar.Name = "btnVoltar";
      this.btnVoltar.Size = new System.Drawing.Size(150, 34);
      this.btnVoltar.TabIndex = 0;
      this.btnVoltar.Text = "Voltar a evidenciar";
      this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
      //
      // btnAtualizar
      //
      this.btnAtualizar.Location = new System.Drawing.Point(161, 3);
      this.btnAtualizar.Name = "btnAtualizar";
      this.btnAtualizar.Size = new System.Drawing.Size(130, 34);
      this.btnAtualizar.TabIndex = 1;
      this.btnAtualizar.Text = "Atualizar do Jira";
      this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
      //
      // btnNovoCenario
      //
      this.btnNovoCenario.Location = new System.Drawing.Point(299, 3);
      this.btnNovoCenario.Name = "btnNovoCenario";
      this.btnNovoCenario.Size = new System.Drawing.Size(110, 34);
      this.btnNovoCenario.TabIndex = 2;
      this.btnNovoCenario.Text = "Novo cenário";
      this.btnNovoCenario.Click += new System.EventHandler(this.btnNovoCenario_Click);
      //
      // btnDefeito
      //
      this.btnDefeito.Location = new System.Drawing.Point(417, 3);
      this.btnDefeito.Name = "btnDefeito";
      this.btnDefeito.Size = new System.Drawing.Size(140, 34);
      this.btnDefeito.TabIndex = 3;
      this.btnDefeito.Text = "Registrar defeito";
      this.btnDefeito.Click += new System.EventHandler(this.btnDefeito_Click);
      //
      // btnAjustarHorario
      //
      this.btnAjustarHorario.Location = new System.Drawing.Point(565, 3);
      this.btnAjustarHorario.Name = "btnAjustarHorario";
      this.btnAjustarHorario.Size = new System.Drawing.Size(120, 34);
      this.btnAjustarHorario.TabIndex = 4;
      this.btnAjustarHorario.Text = "Ajustar horário";
      this.btnAjustarHorario.Visible = false;
      this.btnAjustarHorario.Click += new System.EventHandler(this.btnAjustarHorario_Click);
      //
      // flpBotoesDireita
      //
      this.flpBotoesDireita.AutoSize = true;
      this.flpBotoesDireita.Controls.Add(this.btnSalvar);
      this.flpBotoesDireita.Controls.Add(this.btnGerar);
      this.flpBotoesDireita.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoesDireita.Location = new System.Drawing.Point(1332, 14);
      this.flpBotoesDireita.Name = "flpBotoesDireita";
      this.flpBotoesDireita.Size = new System.Drawing.Size(208, 48);
      this.flpBotoesDireita.TabIndex = 1;
      this.flpBotoesDireita.WrapContents = false;
      //
      // btnSalvar
      //
      this.btnSalvar.Location = new System.Drawing.Point(3, 3);
      this.btnSalvar.Name = "btnSalvar";
      this.btnSalvar.Size = new System.Drawing.Size(70, 34);
      this.btnSalvar.TabIndex = 0;
      this.btnSalvar.Text = "Salvar";
      this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
      //
      // btnGerar
      //
      this.btnGerar.Location = new System.Drawing.Point(78, 3);
      this.btnGerar.Margin = new System.Windows.Forms.Padding(0);
      this.btnGerar.Name = "btnGerar";
      this.btnGerar.Size = new System.Drawing.Size(130, 34);
      this.btnGerar.TabIndex = 1;
      this.btnGerar.Text = "Gerar documento";
      this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
      //
      // RevisaoForm
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.ClientSize = new System.Drawing.Size(1560, 800);
      this.Controls.Add(this.pnlDireita);
      this.Controls.Add(this.pnlEsquerda);
      this.Controls.Add(this.pnlRodape);
      this.MinimumSize = new System.Drawing.Size(900, 520);
      this.Name = "RevisaoForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Revisão";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RevisaoForm_FormClosing);
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RevisaoForm_FormClosed);
      this.pnlDireita.ResumeLayout(false);
      this.crtLista.ResumeLayout(false);
      this.pnlEsquerda.ResumeLayout(false);
      this.grpObservacoes.ResumeLayout(false);
      this.grpObservacoes.PerformLayout();
      this.grpResultado.ResumeLayout(false);
      this.flpResultado.ResumeLayout(false);
      this.flpResultado.PerformLayout();
      this.pnlTopoEsquerda.ResumeLayout(false);
      this.pnlTopoEsquerda.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoesEsquerda.ResumeLayout(false);
      this.flpBotoesDireita.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlDireita;
    private AppsCm.Visual.Cartao crtLista;
    private System.Windows.Forms.FlowLayoutPanel flpEvidencias;
    private System.Windows.Forms.Panel pnlEsquerda;
    private System.Windows.Forms.GroupBox grpObservacoes;
    private System.Windows.Forms.TextBox txtObservacoes;
    private System.Windows.Forms.Panel pnlEspacoBaixo;
    private System.Windows.Forms.GroupBox grpResultado;
    private System.Windows.Forms.FlowLayoutPanel flpResultado;
    private System.Windows.Forms.RadioButton rbAprovado;
    private System.Windows.Forms.RadioButton rbReprovado;
    private System.Windows.Forms.RadioButton rbRessalvas;
    private System.Windows.Forms.Panel pnlEspacoCima;
    private System.Windows.Forms.Panel pnlTopoEsquerda;
    private TestEvidence.UI.CabecalhoSessaoPanel cabecalho;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoesEsquerda;
    private AppsCm.Visual.BotaoSecundario btnVoltar;
    private AppsCm.Visual.BotaoSecundario btnAtualizar;
    private AppsCm.Visual.BotaoSecundario btnNovoCenario;
    private AppsCm.Visual.BotaoSecundario btnDefeito;
    private AppsCm.Visual.BotaoSecundario btnAjustarHorario;
    private System.Windows.Forms.FlowLayoutPanel flpBotoesDireita;
    private AppsCm.Visual.BotaoSecundario btnSalvar;
    private AppsCm.Visual.BotaoPrimario btnGerar;
  }
}
