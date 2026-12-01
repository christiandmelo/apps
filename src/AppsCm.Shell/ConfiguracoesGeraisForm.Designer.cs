#nullable disable
namespace AppsCm.Shell
{
  partial class ConfiguracoesGeraisForm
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
      this.abas = new AppsCm.Visual.AbasTema();
      this.tabClientes = new System.Windows.Forms.TabPage();
      this.pnlClientes = new System.Windows.Forms.Panel();
      this.crtArvore = new AppsCm.Visual.Cartao();
      this.arvore = new System.Windows.Forms.TreeView();
      this.flpAcoesCliente = new System.Windows.Forms.FlowLayoutPanel();
      this.btnNovoCliente = new AppsCm.Visual.BotaoPrimario();
      this.btnNovoProjeto = new AppsCm.Visual.BotaoSecundario();
      this.btnRenomear = new AppsCm.Visual.BotaoSecundario();
      this.btnChaveJira = new AppsCm.Visual.BotaoSecundario();
      this.btnAlternarAtivo = new AppsCm.Visual.BotaoPerigo();
      this.pnlTopo = new System.Windows.Forms.Panel();
      this.txtFiltroCliente = new AppsCm.Visual.CampoTexto();
      this.chkMostrarInativos = new System.Windows.Forms.CheckBox();
      this.lblAvisoCatalogo = new System.Windows.Forms.Label();
      this.tabJira = new System.Windows.Forms.TabPage();
      this.pnlJira = new System.Windows.Forms.Panel();
      this.flpTeste = new System.Windows.Forms.FlowLayoutPanel();
      this.btnTestar = new AppsCm.Visual.BotaoSecundario();
      this.lblResultadoTeste = new System.Windows.Forms.Label();
      this.tblJira = new System.Windows.Forms.TableLayoutPanel();
      this.rotUrl = new AppsCm.Visual.Rotulo();
      this.txtUrl = new AppsCm.Visual.CampoTexto();
      this.rotToken = new AppsCm.Visual.Rotulo();
      this.txtToken = new AppsCm.Visual.CampoTexto();
      this.rotHeaders = new AppsCm.Visual.Rotulo();
      this.txtHeaders = new AppsCm.Visual.CampoTexto();
      this.rotTimeout = new AppsCm.Visual.Rotulo();
      this.numTimeout = new System.Windows.Forms.NumericUpDown();
      this.rotSsl = new AppsCm.Visual.Rotulo();
      this.chkVerificarSsl = new System.Windows.Forms.CheckBox();
      this.lblAvisoJira = new System.Windows.Forms.Label();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnSalvar = new AppsCm.Visual.BotaoPrimario();
      this.btnFechar = new AppsCm.Visual.BotaoSecundario();
      this.pnlCorpo.SuspendLayout();
      this.abas.SuspendLayout();
      this.tabClientes.SuspendLayout();
      this.pnlClientes.SuspendLayout();
      this.crtArvore.SuspendLayout();
      this.flpAcoesCliente.SuspendLayout();
      this.pnlTopo.SuspendLayout();
      this.tabJira.SuspendLayout();
      this.pnlJira.SuspendLayout();
      this.flpTeste.SuspendLayout();
      this.tblJira.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
      this.pnlRodape.SuspendLayout();
      this.flpBotoes.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlCorpo
      //
      this.pnlCorpo.Controls.Add(this.abas);
      this.pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlCorpo.Location = new System.Drawing.Point(0, 0);
      this.pnlCorpo.Name = "pnlCorpo";
      this.pnlCorpo.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
      this.pnlCorpo.Size = new System.Drawing.Size(780, 478);
      this.pnlCorpo.TabIndex = 0;
      //
      // abas
      //
      this.abas.Controls.Add(this.tabClientes);
      this.abas.Controls.Add(this.tabJira);
      this.abas.Dock = System.Windows.Forms.DockStyle.Fill;
      this.abas.Location = new System.Drawing.Point(20, 16);
      this.abas.Name = "abas";
      this.abas.SelectedIndex = 0;
      this.abas.Size = new System.Drawing.Size(740, 446);
      this.abas.TabIndex = 0;
      this.abas.SelectedIndexChanged += new System.EventHandler(this.abas_SelectedIndexChanged);
      //
      // tabClientes
      //
      this.tabClientes.Controls.Add(this.pnlClientes);
      this.tabClientes.Location = new System.Drawing.Point(4, 36);
      this.tabClientes.Name = "tabClientes";
      this.tabClientes.Size = new System.Drawing.Size(732, 406);
      this.tabClientes.TabIndex = 0;
      this.tabClientes.Text = "Clientes e projetos";
      //
      // pnlClientes
      //
      this.pnlClientes.Controls.Add(this.crtArvore);
      this.pnlClientes.Controls.Add(this.flpAcoesCliente);
      this.pnlClientes.Controls.Add(this.pnlTopo);
      this.pnlClientes.Controls.Add(this.lblAvisoCatalogo);
      this.pnlClientes.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlClientes.Location = new System.Drawing.Point(0, 0);
      this.pnlClientes.Name = "pnlClientes";
      this.pnlClientes.Padding = new System.Windows.Forms.Padding(8);
      this.pnlClientes.Size = new System.Drawing.Size(732, 406);
      this.pnlClientes.TabIndex = 0;
      //
      // crtArvore
      //
      this.crtArvore.Controls.Add(this.arvore);
      this.crtArvore.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtArvore.Location = new System.Drawing.Point(8, 48);
      this.crtArvore.Name = "crtArvore";
      this.crtArvore.Size = new System.Drawing.Size(716, 270);
      this.crtArvore.TabIndex = 0;
      //
      // arvore
      //
      this.arvore.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.arvore.Dock = System.Windows.Forms.DockStyle.Fill;
      this.arvore.HideSelection = false;
      this.arvore.ItemHeight = 26;
      this.arvore.Location = new System.Drawing.Point(1, 1);
      this.arvore.Name = "arvore";
      this.arvore.ShowLines = false;
      this.arvore.Size = new System.Drawing.Size(714, 268);
      this.arvore.TabIndex = 0;
      this.arvore.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.arvore_AfterSelect);
      //
      // flpAcoesCliente
      //
      this.flpAcoesCliente.AutoSize = true;
      this.flpAcoesCliente.Controls.Add(this.btnNovoCliente);
      this.flpAcoesCliente.Controls.Add(this.btnNovoProjeto);
      this.flpAcoesCliente.Controls.Add(this.btnRenomear);
      this.flpAcoesCliente.Controls.Add(this.btnChaveJira);
      this.flpAcoesCliente.Controls.Add(this.btnAlternarAtivo);
      this.flpAcoesCliente.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.flpAcoesCliente.Location = new System.Drawing.Point(8, 318);
      this.flpAcoesCliente.Name = "flpAcoesCliente";
      this.flpAcoesCliente.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
      this.flpAcoesCliente.Size = new System.Drawing.Size(716, 80);
      this.flpAcoesCliente.TabIndex = 1;
      //
      // btnNovoCliente
      //
      this.btnNovoCliente.Location = new System.Drawing.Point(0, 10);
      this.btnNovoCliente.Name = "btnNovoCliente";
      this.btnNovoCliente.Size = new System.Drawing.Size(120, 34);
      this.btnNovoCliente.TabIndex = 0;
      this.btnNovoCliente.Text = "Novo cliente";
      this.btnNovoCliente.Click += new System.EventHandler(this.btnNovoCliente_Click);
      //
      // btnNovoProjeto
      //
      this.btnNovoProjeto.Location = new System.Drawing.Point(128, 10);
      this.btnNovoProjeto.Name = "btnNovoProjeto";
      this.btnNovoProjeto.Size = new System.Drawing.Size(120, 34);
      this.btnNovoProjeto.TabIndex = 1;
      this.btnNovoProjeto.Text = "Novo projeto";
      this.btnNovoProjeto.Click += new System.EventHandler(this.btnNovoProjeto_Click);
      //
      // btnRenomear
      //
      this.btnRenomear.Location = new System.Drawing.Point(256, 10);
      this.btnRenomear.Name = "btnRenomear";
      this.btnRenomear.Size = new System.Drawing.Size(100, 34);
      this.btnRenomear.TabIndex = 2;
      this.btnRenomear.Text = "Renomear";
      this.btnRenomear.Click += new System.EventHandler(this.btnRenomear_Click);
      //
      // btnChaveJira
      //
      this.btnChaveJira.Location = new System.Drawing.Point(364, 10);
      this.btnChaveJira.Name = "btnChaveJira";
      this.btnChaveJira.Size = new System.Drawing.Size(120, 34);
      this.btnChaveJira.TabIndex = 3;
      this.btnChaveJira.Text = "Chave do Jira";
      this.btnChaveJira.Click += new System.EventHandler(this.btnChaveJira_Click);
      //
      // btnAlternarAtivo
      //
      this.btnAlternarAtivo.Location = new System.Drawing.Point(492, 10);
      this.btnAlternarAtivo.Name = "btnAlternarAtivo";
      this.btnAlternarAtivo.Size = new System.Drawing.Size(100, 34);
      this.btnAlternarAtivo.TabIndex = 4;
      this.btnAlternarAtivo.Text = "Desativar";
      this.btnAlternarAtivo.Click += new System.EventHandler(this.btnAlternarAtivo_Click);
      //
      // pnlTopo
      //
      this.pnlTopo.Controls.Add(this.txtFiltroCliente);
      this.pnlTopo.Controls.Add(this.chkMostrarInativos);
      this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlTopo.Location = new System.Drawing.Point(8, 8);
      this.pnlTopo.Name = "pnlTopo";
      this.pnlTopo.Size = new System.Drawing.Size(716, 40);
      this.pnlTopo.TabIndex = 2;
      //
      // txtFiltroCliente
      //
      this.txtFiltroCliente.Location = new System.Drawing.Point(0, 2);
      this.txtFiltroCliente.Name = "txtFiltroCliente";
      this.txtFiltroCliente.PlaceholderText = "Filtrar por cliente";
      this.txtFiltroCliente.Size = new System.Drawing.Size(260, 28);
      this.txtFiltroCliente.TabIndex = 0;
      this.txtFiltroCliente.TextChanged += new System.EventHandler(this.txtFiltroCliente_TextChanged);
      //
      // chkMostrarInativos
      //
      this.chkMostrarInativos.AutoSize = true;
      this.chkMostrarInativos.Location = new System.Drawing.Point(280, 6);
      this.chkMostrarInativos.Name = "chkMostrarInativos";
      this.chkMostrarInativos.Size = new System.Drawing.Size(122, 21);
      this.chkMostrarInativos.TabIndex = 1;
      this.chkMostrarInativos.Text = "Mostrar inativos";
      this.chkMostrarInativos.UseVisualStyleBackColor = true;
      this.chkMostrarInativos.CheckedChanged += new System.EventHandler(this.chkMostrarInativos_CheckedChanged);
      //
      // lblAvisoCatalogo
      //
      this.lblAvisoCatalogo.AutoSize = true;
      this.lblAvisoCatalogo.Dock = System.Windows.Forms.DockStyle.Top;
      this.lblAvisoCatalogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
      this.lblAvisoCatalogo.Location = new System.Drawing.Point(8, 8);
      this.lblAvisoCatalogo.MaximumSize = new System.Drawing.Size(700, 0);
      this.lblAvisoCatalogo.Name = "lblAvisoCatalogo";
      this.lblAvisoCatalogo.Size = new System.Drawing.Size(0, 17);
      this.lblAvisoCatalogo.TabIndex = 3;
      this.lblAvisoCatalogo.Visible = false;
      //
      // tabJira
      //
      this.tabJira.Controls.Add(this.pnlJira);
      this.tabJira.Location = new System.Drawing.Point(4, 36);
      this.tabJira.Name = "tabJira";
      this.tabJira.Size = new System.Drawing.Size(732, 406);
      this.tabJira.TabIndex = 1;
      this.tabJira.Text = "Jira";
      //
      // pnlJira
      //
      this.pnlJira.Controls.Add(this.flpTeste);
      this.pnlJira.Controls.Add(this.tblJira);
      this.pnlJira.Controls.Add(this.lblAvisoJira);
      this.pnlJira.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlJira.Location = new System.Drawing.Point(0, 0);
      this.pnlJira.Name = "pnlJira";
      this.pnlJira.Padding = new System.Windows.Forms.Padding(8);
      this.pnlJira.Size = new System.Drawing.Size(732, 406);
      this.pnlJira.TabIndex = 0;
      //
      // flpTeste
      //
      this.flpTeste.AutoSize = true;
      this.flpTeste.Controls.Add(this.btnTestar);
      this.flpTeste.Controls.Add(this.lblResultadoTeste);
      this.flpTeste.Dock = System.Windows.Forms.DockStyle.Top;
      this.flpTeste.Location = new System.Drawing.Point(8, 262);
      this.flpTeste.Name = "flpTeste";
      this.flpTeste.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
      this.flpTeste.Size = new System.Drawing.Size(716, 46);
      this.flpTeste.TabIndex = 0;
      //
      // btnTestar
      //
      this.btnTestar.Location = new System.Drawing.Point(8, 4);
      this.btnTestar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
      this.btnTestar.Name = "btnTestar";
      this.btnTestar.Size = new System.Drawing.Size(140, 34);
      this.btnTestar.TabIndex = 0;
      this.btnTestar.Text = "Testar conexão";
      this.btnTestar.Click += new System.EventHandler(this.btnTestar_Click);
      //
      // lblResultadoTeste
      //
      this.lblResultadoTeste.AutoSize = true;
      this.lblResultadoTeste.Location = new System.Drawing.Point(160, 12);
      this.lblResultadoTeste.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
      this.lblResultadoTeste.MaximumSize = new System.Drawing.Size(560, 0);
      this.lblResultadoTeste.Name = "lblResultadoTeste";
      this.lblResultadoTeste.Size = new System.Drawing.Size(0, 17);
      this.lblResultadoTeste.TabIndex = 1;
      //
      // tblJira
      //
      this.tblJira.AutoSize = true;
      this.tblJira.ColumnCount = 2;
      this.tblJira.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
      this.tblJira.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tblJira.Controls.Add(this.rotUrl, 0, 0);
      this.tblJira.Controls.Add(this.txtUrl, 1, 0);
      this.tblJira.Controls.Add(this.rotToken, 0, 1);
      this.tblJira.Controls.Add(this.txtToken, 1, 1);
      this.tblJira.Controls.Add(this.rotHeaders, 0, 2);
      this.tblJira.Controls.Add(this.txtHeaders, 1, 2);
      this.tblJira.Controls.Add(this.rotTimeout, 0, 3);
      this.tblJira.Controls.Add(this.numTimeout, 1, 3);
      this.tblJira.Controls.Add(this.rotSsl, 0, 4);
      this.tblJira.Controls.Add(this.chkVerificarSsl, 1, 4);
      this.tblJira.Dock = System.Windows.Forms.DockStyle.Top;
      this.tblJira.Location = new System.Drawing.Point(8, 25);
      this.tblJira.Name = "tblJira";
      this.tblJira.Padding = new System.Windows.Forms.Padding(8);
      this.tblJira.RowCount = 5;
      this.tblJira.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
      this.tblJira.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
      this.tblJira.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
      this.tblJira.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
      this.tblJira.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
      this.tblJira.Size = new System.Drawing.Size(716, 237);
      this.tblJira.TabIndex = 1;
      //
      // rotUrl
      //
      this.rotUrl.AutoSize = false;
      this.rotUrl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotUrl.Location = new System.Drawing.Point(11, 11);
      this.rotUrl.Name = "rotUrl";
      this.rotUrl.Size = new System.Drawing.Size(124, 38);
      this.rotUrl.TabIndex = 0;
      this.rotUrl.Text = "URL";
      this.rotUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // txtUrl
      //
      this.txtUrl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtUrl.Location = new System.Drawing.Point(141, 11);
      this.txtUrl.Name = "txtUrl";
      this.txtUrl.PlaceholderText = "ex.: https://jiraproducao.totvs.com.br";
      this.txtUrl.Size = new System.Drawing.Size(564, 28);
      this.txtUrl.TabIndex = 1;
      //
      // rotToken
      //
      this.rotToken.AutoSize = false;
      this.rotToken.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotToken.Location = new System.Drawing.Point(11, 49);
      this.rotToken.Name = "rotToken";
      this.rotToken.Size = new System.Drawing.Size(124, 38);
      this.rotToken.TabIndex = 2;
      this.rotToken.Text = "Token";
      this.rotToken.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // txtToken
      //
      this.txtToken.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtToken.Location = new System.Drawing.Point(141, 49);
      this.txtToken.Name = "txtToken";
      this.txtToken.Size = new System.Drawing.Size(564, 28);
      this.txtToken.TabIndex = 3;
      this.txtToken.UseSystemPasswordChar = true;
      this.txtToken.TextChanged += new System.EventHandler(this.txtToken_TextChanged);
      //
      // rotHeaders
      //
      this.rotHeaders.AutoSize = false;
      this.rotHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotHeaders.Location = new System.Drawing.Point(11, 87);
      this.rotHeaders.Name = "rotHeaders";
      this.rotHeaders.Size = new System.Drawing.Size(124, 100);
      this.rotHeaders.TabIndex = 4;
      this.rotHeaders.Text = "Headers extras";
      this.rotHeaders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // txtHeaders
      //
      this.txtHeaders.AcceptsReturn = true;
      this.txtHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtHeaders.Location = new System.Drawing.Point(141, 87);
      this.txtHeaders.Multiline = true;
      this.txtHeaders.Name = "txtHeaders";
      this.txtHeaders.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
      this.txtHeaders.Size = new System.Drawing.Size(564, 100);
      this.txtHeaders.TabIndex = 5;
      this.txtHeaders.WordWrap = false;
      //
      // rotTimeout
      //
      this.rotTimeout.AutoSize = false;
      this.rotTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotTimeout.Location = new System.Drawing.Point(11, 187);
      this.rotTimeout.Name = "rotTimeout";
      this.rotTimeout.Size = new System.Drawing.Size(124, 38);
      this.rotTimeout.TabIndex = 6;
      this.rotTimeout.Text = "Timeout (s)";
      this.rotTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // numTimeout
      //
      this.numTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
      this.numTimeout.Location = new System.Drawing.Point(141, 187);
      this.numTimeout.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
      this.numTimeout.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
      this.numTimeout.Name = "numTimeout";
      this.numTimeout.Size = new System.Drawing.Size(564, 25);
      this.numTimeout.TabIndex = 7;
      this.numTimeout.Value = new decimal(new int[] { 5, 0, 0, 0 });
      //
      // rotSsl
      //
      this.rotSsl.AutoSize = false;
      this.rotSsl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rotSsl.Location = new System.Drawing.Point(11, 225);
      this.rotSsl.Name = "rotSsl";
      this.rotSsl.Size = new System.Drawing.Size(124, 1);
      this.rotSsl.TabIndex = 8;
      this.rotSsl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      //
      // chkVerificarSsl
      //
      this.chkVerificarSsl.AutoSize = true;
      this.chkVerificarSsl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.chkVerificarSsl.Location = new System.Drawing.Point(141, 225);
      this.chkVerificarSsl.Name = "chkVerificarSsl";
      this.chkVerificarSsl.Size = new System.Drawing.Size(564, 1);
      this.chkVerificarSsl.TabIndex = 9;
      this.chkVerificarSsl.Text = "Verificar certificado SSL";
      this.chkVerificarSsl.UseVisualStyleBackColor = true;
      //
      // lblAvisoJira
      //
      this.lblAvisoJira.AutoSize = true;
      this.lblAvisoJira.Dock = System.Windows.Forms.DockStyle.Top;
      this.lblAvisoJira.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
      this.lblAvisoJira.Location = new System.Drawing.Point(8, 8);
      this.lblAvisoJira.MaximumSize = new System.Drawing.Size(600, 0);
      this.lblAvisoJira.Name = "lblAvisoJira";
      this.lblAvisoJira.Padding = new System.Windows.Forms.Padding(8);
      this.lblAvisoJira.Size = new System.Drawing.Size(16, 33);
      this.lblAvisoJira.TabIndex = 2;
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
      this.flpBotoes.Controls.Add(this.btnSalvar);
      this.flpBotoes.Controls.Add(this.btnFechar);
      this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
      this.flpBotoes.Location = new System.Drawing.Point(560, 14);
      this.flpBotoes.Name = "flpBotoes";
      this.flpBotoes.Size = new System.Drawing.Size(200, 48);
      this.flpBotoes.TabIndex = 0;
      this.flpBotoes.WrapContents = false;
      //
      // btnSalvar
      //
      this.btnSalvar.Location = new System.Drawing.Point(88, 0);
      this.btnSalvar.Margin = new System.Windows.Forms.Padding(0);
      this.btnSalvar.Name = "btnSalvar";
      this.btnSalvar.Size = new System.Drawing.Size(112, 34);
      this.btnSalvar.TabIndex = 0;
      this.btnSalvar.Text = "Salvar Jira";
      this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
      //
      // btnFechar
      //
      this.btnFechar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnFechar.Location = new System.Drawing.Point(0, 0);
      this.btnFechar.Name = "btnFechar";
      this.btnFechar.Size = new System.Drawing.Size(80, 34);
      this.btnFechar.TabIndex = 1;
      this.btnFechar.Text = "Fechar";
      //
      // ConfiguracoesGeraisForm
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
      this.Name = "ConfiguracoesGeraisForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Configurações gerais";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ConfiguracoesGeraisForm_FormClosed);
      this.pnlCorpo.ResumeLayout(false);
      this.abas.ResumeLayout(false);
      this.tabClientes.ResumeLayout(false);
      this.pnlClientes.ResumeLayout(false);
      this.pnlClientes.PerformLayout();
      this.crtArvore.ResumeLayout(false);
      this.flpAcoesCliente.ResumeLayout(false);
      this.pnlTopo.ResumeLayout(false);
      this.pnlTopo.PerformLayout();
      this.tabJira.ResumeLayout(false);
      this.pnlJira.ResumeLayout(false);
      this.pnlJira.PerformLayout();
      this.flpTeste.ResumeLayout(false);
      this.flpTeste.PerformLayout();
      this.tblJira.ResumeLayout(false);
      this.tblJira.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpBotoes.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private AppsCm.Visual.AbasTema abas;
    private System.Windows.Forms.TabPage tabClientes;
    private System.Windows.Forms.Panel pnlClientes;
    private AppsCm.Visual.Cartao crtArvore;
    private System.Windows.Forms.TreeView arvore;
    private System.Windows.Forms.FlowLayoutPanel flpAcoesCliente;
    private AppsCm.Visual.BotaoPrimario btnNovoCliente;
    private AppsCm.Visual.BotaoSecundario btnNovoProjeto;
    private AppsCm.Visual.BotaoSecundario btnRenomear;
    private AppsCm.Visual.BotaoSecundario btnChaveJira;
    private AppsCm.Visual.BotaoPerigo btnAlternarAtivo;
    private System.Windows.Forms.Panel pnlTopo;
    private AppsCm.Visual.CampoTexto txtFiltroCliente;
    private System.Windows.Forms.CheckBox chkMostrarInativos;
    private System.Windows.Forms.Label lblAvisoCatalogo;
    private System.Windows.Forms.TabPage tabJira;
    private System.Windows.Forms.Panel pnlJira;
    private System.Windows.Forms.FlowLayoutPanel flpTeste;
    private AppsCm.Visual.BotaoSecundario btnTestar;
    private System.Windows.Forms.Label lblResultadoTeste;
    private System.Windows.Forms.TableLayoutPanel tblJira;
    private AppsCm.Visual.Rotulo rotUrl;
    private AppsCm.Visual.CampoTexto txtUrl;
    private AppsCm.Visual.Rotulo rotToken;
    private AppsCm.Visual.CampoTexto txtToken;
    private AppsCm.Visual.Rotulo rotHeaders;
    private AppsCm.Visual.CampoTexto txtHeaders;
    private AppsCm.Visual.Rotulo rotTimeout;
    private System.Windows.Forms.NumericUpDown numTimeout;
    private AppsCm.Visual.Rotulo rotSsl;
    private System.Windows.Forms.CheckBox chkVerificarSsl;
    private System.Windows.Forms.Label lblAvisoJira;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpBotoes;
    private AppsCm.Visual.BotaoPrimario btnSalvar;
    private AppsCm.Visual.BotaoSecundario btnFechar;
  }
}
