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
      pnlCorpo = new Panel();
      pnlConteudo = new Panel();
      crtLista = new AppsCm.Visual.Cartao();
      lstCenarios = new AppsCm.Visual.ListaTema();
      colCenario = new ColumnHeader();
      colResultado = new ColumnHeader();
      colPrints = new ColumnHeader();
      colInicio = new ColumnHeader();
      flpLaterais = new FlowLayoutPanel();
      btnSubir = new AppsCm.Visual.BotaoSecundario();
      btnDescer = new AppsCm.Visual.BotaoSecundario();
      lblAviso = new Label();
      rotIntro = new AppsCm.Visual.RotuloSecundario();
      pnlRodape = new AppsCm.Visual.FaixaComBorda();
      flpBotoes = new FlowLayoutPanel();
      btnGerar = new AppsCm.Visual.BotaoPrimario();
      btnCancelar = new AppsCm.Visual.BotaoSecundario();
      pnlCorpo.SuspendLayout();
      pnlConteudo.SuspendLayout();
      crtLista.SuspendLayout();
      flpLaterais.SuspendLayout();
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
      pnlCorpo.Size = new Size(900, 438);
      pnlCorpo.TabIndex = 0;
      // 
      // pnlConteudo
      // 
      pnlConteudo.Controls.Add(crtLista);
      pnlConteudo.Controls.Add(flpLaterais);
      pnlConteudo.Controls.Add(lblAviso);
      pnlConteudo.Controls.Add(rotIntro);
      pnlConteudo.Dock = DockStyle.Fill;
      pnlConteudo.Location = new Point(20, 16);
      pnlConteudo.Name = "pnlConteudo";
      pnlConteudo.Size = new Size(860, 406);
      pnlConteudo.TabIndex = 0;
      // 
      // crtLista
      // 
      crtLista.Controls.Add(lstCenarios);
      crtLista.Dock = DockStyle.Fill;
      crtLista.Location = new Point(0, 17);
      crtLista.Name = "crtLista";
      crtLista.Size = new Size(732, 369);
      crtLista.TabIndex = 0;
      // 
      // lstCenarios
      // 
      lstCenarios.CheckBoxes = true;
      lstCenarios.Columns.AddRange(new ColumnHeader[] { colCenario, colResultado, colPrints, colInicio });
      lstCenarios.Dock = DockStyle.Fill;
      lstCenarios.FullRowSelect = true;
      lstCenarios.Location = new Point(1, 1);
      lstCenarios.MultiSelect = false;
      lstCenarios.Name = "lstCenarios";
      lstCenarios.Size = new Size(730, 367);
      lstCenarios.TabIndex = 0;
      lstCenarios.UseCompatibleStateImageBehavior = false;
      lstCenarios.ItemCheck += lstCenarios_ItemCheck;
      lstCenarios.ItemChecked += lstCenarios_ItemChecked;
      lstCenarios.SelectedIndexChanged += lstCenarios_SelectedIndexChanged;
      lstCenarios.Resize += lstCenarios_Resize;
      // 
      // colCenario
      // 
      colCenario.Text = "Cenário";
      colCenario.Width = 400;
      // 
      // colResultado
      // 
      colResultado.Text = "Resultado";
      colResultado.Width = 165;
      // 
      // colPrints
      // 
      colPrints.Text = "Prints";
      colPrints.Width = 90;
      // 
      // colInicio
      // 
      colInicio.Text = "Início";
      colInicio.Width = 75;
      // 
      // flpLaterais
      // 
      flpLaterais.Controls.Add(btnSubir);
      flpLaterais.Controls.Add(btnDescer);
      flpLaterais.Dock = DockStyle.Right;
      flpLaterais.FlowDirection = FlowDirection.TopDown;
      flpLaterais.Location = new Point(732, 17);
      flpLaterais.Name = "flpLaterais";
      flpLaterais.Padding = new Padding(12, 0, 0, 0);
      flpLaterais.Size = new Size(128, 369);
      flpLaterais.TabIndex = 1;
      flpLaterais.WrapContents = false;
      // 
      // btnSubir
      // 
      btnSubir.AutoSize = false;
      btnSubir.Location = new Point(12, 0);
      btnSubir.Margin = new Padding(0, 0, 0, 8);
      btnSubir.MinimumSize = new Size(0, 0);
      btnSubir.Name = "btnSubir";
      btnSubir.Size = new Size(108, 34);
      btnSubir.TabIndex = 0;
      btnSubir.Text = "Subir";
      btnSubir.Click += btnSubir_Click;
      // 
      // btnDescer
      // 
      btnDescer.AutoSize = false;
      btnDescer.Location = new Point(12, 42);
      btnDescer.Margin = new Padding(0, 0, 0, 8);
      btnDescer.MinimumSize = new Size(0, 0);
      btnDescer.Name = "btnDescer";
      btnDescer.Size = new Size(108, 34);
      btnDescer.TabIndex = 1;
      btnDescer.Text = "Descer";
      btnDescer.Click += btnDescer_Click;
      // 
      // lblAviso
      // 
      lblAviso.Dock = DockStyle.Bottom;
      lblAviso.ForeColor = Color.FromArgb(166, 100, 0);
      lblAviso.Location = new Point(0, 386);
      lblAviso.Name = "lblAviso";
      lblAviso.Size = new Size(860, 20);
      lblAviso.TabIndex = 2;
      lblAviso.Text = "O cenário em captura não pode ser incluído: pause ou finalize a captura antes.";
      lblAviso.TextAlign = ContentAlignment.BottomLeft;
      // 
      // rotIntro
      // 
      rotIntro.Dock = DockStyle.Top;
      rotIntro.Location = new Point(0, 0);
      rotIntro.Name = "rotIntro";
      rotIntro.Size = new Size(0, 17);
      rotIntro.TabIndex = 3;
      // 
      // pnlRodape
      // 
      pnlRodape.BordaEmCima = true;
      pnlRodape.Controls.Add(flpBotoes);
      pnlRodape.Dock = DockStyle.Bottom;
      pnlRodape.Location = new Point(0, 438);
      pnlRodape.Name = "pnlRodape";
      pnlRodape.Padding = new Padding(20, 14, 20, 0);
      pnlRodape.Size = new Size(900, 62);
      pnlRodape.TabIndex = 1;
      // 
      // flpBotoes
      // 
      flpBotoes.AutoSize = true;
      flpBotoes.Controls.Add(btnGerar);
      flpBotoes.Controls.Add(btnCancelar);
      flpBotoes.Dock = DockStyle.Right;
      flpBotoes.FlowDirection = FlowDirection.RightToLeft;
      flpBotoes.Location = new Point(634, 14);
      flpBotoes.Name = "flpBotoes";
      flpBotoes.Size = new Size(246, 48);
      flpBotoes.TabIndex = 0;
      flpBotoes.WrapContents = false;
      // 
      // btnGerar
      // 
      btnGerar.DialogResult = DialogResult.OK;
      btnGerar.Location = new Point(99, 0);
      btnGerar.Margin = new Padding(0);
      btnGerar.Name = "btnGerar";
      btnGerar.Size = new Size(147, 34);
      btnGerar.TabIndex = 0;
      btnGerar.Text = "Gerar documento";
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
      // DocumentoTarefaForm
      // 
      AcceptButton = btnGerar;
      AutoScaleDimensions = new SizeF(96F, 96F);
      AutoScaleMode = AutoScaleMode.Dpi;
      CancelButton = btnCancelar;
      ClientSize = new Size(900, 500);
      Controls.Add(pnlCorpo);
      Controls.Add(pnlRodape);
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "DocumentoTarefaForm";
      ShowInTaskbar = false;
      StartPosition = FormStartPosition.CenterParent;
      Text = "Documento da tarefa";
      pnlCorpo.ResumeLayout(false);
      pnlConteudo.ResumeLayout(false);
      pnlConteudo.PerformLayout();
      crtLista.ResumeLayout(false);
      flpLaterais.ResumeLayout(false);
      pnlRodape.ResumeLayout(false);
      pnlRodape.PerformLayout();
      flpBotoes.ResumeLayout(false);
      flpBotoes.PerformLayout();
      ResumeLayout(false);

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
