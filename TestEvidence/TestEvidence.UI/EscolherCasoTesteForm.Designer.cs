#nullable disable
namespace TestEvidence.UI
{
  partial class EscolherCasoTesteForm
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
      this.tblGrade = new System.Windows.Forms.TableLayoutPanel();
      this.crtLista = new AppsCm.Visual.Cartao();
      this.lstCasos = new AppsCm.Visual.ListaTema();
      this.colCaso = new System.Windows.Forms.ColumnHeader();
      this.colNome = new System.Windows.Forms.ColumnHeader();
      this.colStatus = new System.Windows.Forms.ColumnHeader();
      this.crtDetalhe = new AppsCm.Visual.Cartao();
      this.txtDetalhe = new System.Windows.Forms.TextBox();
      this.rotAviso = new AppsCm.Visual.Rotulo();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnUsar = new AppsCm.Visual.BotaoPrimario();
      this.btnCancelar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.pnlConteudo.SuspendLayout();
      this.tblGrade.SuspendLayout();
      this.crtLista.SuspendLayout();
      this.crtDetalhe.SuspendLayout();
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
      this.pnlCorpo.Size = new System.Drawing.Size(940, 478);
      this.pnlCorpo.TabIndex = 0;
      //
      // pnlConteudo
      //
      this.pnlConteudo.Controls.Add(this.tblGrade);
      this.pnlConteudo.Controls.Add(this.rotAviso);
      this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlConteudo.Location = new System.Drawing.Point(20, 16);
      this.pnlConteudo.Name = "pnlConteudo";
      this.pnlConteudo.Size = new System.Drawing.Size(900, 446);
      this.pnlConteudo.TabIndex = 0;
      //
      // tblGrade
      //
      this.tblGrade.ColumnCount = 3;
      this.tblGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
      this.tblGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
      this.tblGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
      this.tblGrade.Controls.Add(this.crtLista, 0, 0);
      this.tblGrade.Controls.Add(this.crtDetalhe, 2, 0);
      this.tblGrade.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tblGrade.Location = new System.Drawing.Point(0, 28);
      this.tblGrade.Name = "tblGrade";
      this.tblGrade.RowCount = 1;
      this.tblGrade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tblGrade.Size = new System.Drawing.Size(900, 418);
      this.tblGrade.TabIndex = 0;
      //
      // crtLista
      //
      this.crtLista.Controls.Add(this.lstCasos);
      this.crtLista.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtLista.Location = new System.Drawing.Point(3, 3);
      this.crtLista.Name = "crtLista";
      this.crtLista.Size = new System.Drawing.Size(436, 412);
      this.crtLista.TabIndex = 0;
      //
      // lstCasos
      //
      this.lstCasos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colCaso, this.colNome, this.colStatus });
      this.lstCasos.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lstCasos.FullRowSelect = true;
      this.lstCasos.HideSelection = false;
      this.lstCasos.Location = new System.Drawing.Point(1, 1);
      this.lstCasos.MultiSelect = false;
      this.lstCasos.Name = "lstCasos";
      this.lstCasos.Size = new System.Drawing.Size(434, 410);
      this.lstCasos.TabIndex = 0;
      this.lstCasos.UseCompatibleStateImageBehavior = false;
      this.lstCasos.SelectedIndexChanged += new System.EventHandler(this.lstCasos_SelectedIndexChanged);
      this.lstCasos.DoubleClick += new System.EventHandler(this.lstCasos_DoubleClick);
      //
      // colCaso
      //
      this.colCaso.Text = "Caso";
      this.colCaso.Width = 100;
      //
      // colNome
      //
      this.colNome.Text = "Nome";
      this.colNome.Width = 200;
      //
      // colStatus
      //
      this.colStatus.Text = "Status";
      this.colStatus.Width = 80;
      //
      // crtDetalhe
      //
      this.crtDetalhe.Controls.Add(this.txtDetalhe);
      this.crtDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtDetalhe.Location = new System.Drawing.Point(461, 3);
      this.crtDetalhe.Name = "crtDetalhe";
      this.crtDetalhe.Padding = new System.Windows.Forms.Padding(14, 12, 10, 12);
      this.crtDetalhe.Size = new System.Drawing.Size(436, 412);
      this.crtDetalhe.TabIndex = 1;
      //
      // txtDetalhe
      //
      this.txtDetalhe.BackColor = System.Drawing.Color.White;
      this.txtDetalhe.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.txtDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtDetalhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(51)))));
      this.txtDetalhe.Location = new System.Drawing.Point(14, 12);
      this.txtDetalhe.Multiline = true;
      this.txtDetalhe.Name = "txtDetalhe";
      this.txtDetalhe.ReadOnly = true;
      this.txtDetalhe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txtDetalhe.Size = new System.Drawing.Size(412, 388);
      this.txtDetalhe.TabIndex = 0;
      //
      // rotAviso
      //
      this.rotAviso.AutoSize = false;
      this.rotAviso.Dock = System.Windows.Forms.DockStyle.Top;
      this.rotAviso.Location = new System.Drawing.Point(0, 0);
      this.rotAviso.Name = "rotAviso";
      this.rotAviso.Size = new System.Drawing.Size(900, 28);
      this.rotAviso.TabIndex = 1;
      this.rotAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpBotoes);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 478);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(940, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpBotoes
      //
      this.flpBotoes.AutoSize = true;
      this.flpBotoes.Controls.Add(this.btnUsar);
      this.flpBotoes.Controls.Add(this.btnCancelar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(712, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(208, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnUsar
      //
      this.btnUsar.Location = new System.Drawing.Point(88, 0);
      this.btnUsar.Margin = new System.Windows.Forms.Padding(0);
      this.btnUsar.Name = "btnUsar";
      this.btnUsar.Size = new System.Drawing.Size(120, 34);
      this.btnUsar.TabIndex = 0;
      this.btnUsar.Text = "Usar este caso";
      this.btnUsar.Click += new System.EventHandler(this.btnUsar_Click);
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
      // EscolherCasoTesteForm
      //
      this.AcceptButton = this.btnUsar;
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(940, 540);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "EscolherCasoTesteForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Escolher caso de teste";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EscolherCasoTesteForm_FormClosed);
      this.Shown += new System.EventHandler(this.EscolherCasoTesteForm_Shown);
      this.pnlCorpo.ResumeLayout(false);
      this.pnlConteudo.ResumeLayout(false);
      this.tblGrade.ResumeLayout(false);
      this.crtLista.ResumeLayout(false);
      this.crtDetalhe.ResumeLayout(false);
      this.crtDetalhe.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private System.Windows.Forms.Panel pnlConteudo;
    private System.Windows.Forms.TableLayoutPanel tblGrade;
    private AppsCm.Visual.Cartao crtLista;
    private AppsCm.Visual.ListaTema lstCasos;
    private System.Windows.Forms.ColumnHeader colCaso;
    private System.Windows.Forms.ColumnHeader colNome;
    private System.Windows.Forms.ColumnHeader colStatus;
    private AppsCm.Visual.Cartao crtDetalhe;
    private System.Windows.Forms.TextBox txtDetalhe;
    private AppsCm.Visual.Rotulo rotAviso;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnUsar;
    private AppsCm.Visual.BotaoSecundario btnCancelar;
  }
}
