#nullable disable
namespace TestEvidence.UI
{
  partial class MainForm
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
      this.components = new System.ComponentModel.Container();
      this.pnlCorpo = new System.Windows.Forms.Panel();
      this.crtLista = new AppsCm.Visual.Cartao();
      this.lblVazio = new AppsCm.Visual.RotuloSecundario();
      this.lista = new AppsCm.Visual.ListaTema();
      this.colTarefa = new System.Windows.Forms.ColumnHeader();
      this.colCliente = new System.Windows.Forms.ColumnHeader();
      this.colProjeto = new System.Windows.Forms.ColumnHeader();
      this.colTitulo = new System.Windows.Forms.ColumnHeader();
      this.colCenario = new System.Windows.Forms.ColumnHeader();
      this.colInicio = new System.Windows.Forms.ColumnHeader();
      this.colPrints = new System.Windows.Forms.ColumnHeader();
      this.colResultado = new System.Windows.Forms.ColumnHeader();
      this.colStatus = new System.Windows.Forms.ColumnHeader();
      this.colDefeitos = new System.Windows.Forms.ColumnHeader();
      this.menuLista = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.mnuListaRevisao = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaRetomar = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaNovoCenario = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaGerar = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaGerarTarefa = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaDefeito = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaAbrirDoc = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaAbrirPasta = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuListaExcluir = new System.Windows.Forms.ToolStripMenuItem();
      this.pnlFiltros = new System.Windows.Forms.Panel();
      this.flpBusca = new System.Windows.Forms.FlowLayoutPanel();
      this.txtBusca = new AppsCm.Visual.CampoTexto();
      this.chkAgrupar = new System.Windows.Forms.CheckBox();
      this.btnLimpar = new AppsCm.Visual.BotaoSecundario();
      this.lblMostrando = new AppsCm.Visual.RotuloSecundario();
      this.flpCombos = new System.Windows.Forms.FlowLayoutPanel();
      this.rotCliente = new AppsCm.Visual.RotuloSecundario();
      this.cboCliente = new AppsCm.Visual.CampoCombo();
      this.rotProjeto = new AppsCm.Visual.RotuloSecundario();
      this.cboProjeto = new AppsCm.Visual.CampoCombo();
      this.rotStatus = new AppsCm.Visual.RotuloSecundario();
      this.cboStatus = new AppsCm.Visual.CampoCombo();
      this.rotResultado = new AppsCm.Visual.RotuloSecundario();
      this.cboResultado = new AppsCm.Visual.CampoCombo();
      this.pnlRodape = new AppsCm.Visual.FaixaComBorda();
      this.flpAcoes = new System.Windows.Forms.FlowLayoutPanel();
      this.btnRevisao = new AppsCm.Visual.BotaoSecundario();
      this.btnRetomar = new AppsCm.Visual.BotaoSecundario();
      this.btnNovoCenario = new AppsCm.Visual.BotaoSecundario();
      this.btnGerar = new AppsCm.Visual.BotaoSecundario();
      this.btnAbrirDoc = new AppsCm.Visual.BotaoSecundario();
      this.btnAbrirPasta = new AppsCm.Visual.BotaoSecundario();
      this.flpAcoesPerigo = new System.Windows.Forms.FlowLayoutPanel();
      this.btnExcluir = new AppsCm.Visual.BotaoPerigo();
      this.pnlCabecalho = new AppsCm.Visual.FaixaComBorda();
      this.lblTitulo = new System.Windows.Forms.Label();
      this.lblSubtitulo = new AppsCm.Visual.RotuloSecundario();
      this.flpBotoesTopo = new System.Windows.Forms.FlowLayoutPanel();
      this.btnDefeito = new AppsCm.Visual.BotaoSecundario();
      this.btnClientes = new AppsCm.Visual.BotaoSecundario();
      this.btnConfig = new AppsCm.Visual.BotaoSecundario();
      this.btnNova = new AppsCm.Visual.BotaoPrimario();
      this.menuGerar = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.mnuGerarEvidencia = new System.Windows.Forms.ToolStripMenuItem();
      this.mnuGerarTarefa = new System.Windows.Forms.ToolStripMenuItem();
      this.timerBusca = new System.Windows.Forms.Timer(this.components);
      this.pnlCorpo.SuspendLayout();
      this.crtLista.SuspendLayout();
      this.menuLista.SuspendLayout();
      this.pnlFiltros.SuspendLayout();
      this.flpBusca.SuspendLayout();
      this.flpCombos.SuspendLayout();
      this.pnlRodape.SuspendLayout();
      this.flpAcoes.SuspendLayout();
      this.flpAcoesPerigo.SuspendLayout();
      this.pnlCabecalho.SuspendLayout();
      this.flpBotoesTopo.SuspendLayout();
      this.menuGerar.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlCorpo
      //
      this.pnlCorpo.Controls.Add(this.crtLista);
      this.pnlCorpo.Controls.Add(this.pnlFiltros);
      this.pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlCorpo.Location = new System.Drawing.Point(0, 76);
      this.pnlCorpo.Name = "pnlCorpo";
      this.pnlCorpo.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
      this.pnlCorpo.Size = new System.Drawing.Size(1200, 482);
      this.pnlCorpo.TabIndex = 0;
      //
      // crtLista
      //
      this.crtLista.Controls.Add(this.lblVazio);
      this.crtLista.Controls.Add(this.lista);
      this.crtLista.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crtLista.Location = new System.Drawing.Point(20, 92);
      this.crtLista.Name = "crtLista";
      this.crtLista.Size = new System.Drawing.Size(1160, 374);
      this.crtLista.TabIndex = 0;
      //
      // lblVazio
      //
      this.lblVazio.AutoSize = false;
      this.lblVazio.BackColor = System.Drawing.Color.White;
      this.lblVazio.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblVazio.Location = new System.Drawing.Point(1, 1);
      this.lblVazio.Name = "lblVazio";
      this.lblVazio.Size = new System.Drawing.Size(1158, 372);
      this.lblVazio.TabIndex = 1;
      this.lblVazio.Text = "Nenhuma evidência ainda.\nClique em \"Nova evidência\" para começar.";
      this.lblVazio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
      this.lblVazio.Visible = false;
      //
      // lista
      //
      this.lista.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colTarefa, this.colCliente, this.colProjeto, this.colTitulo, this.colCenario, this.colInicio, this.colPrints, this.colResultado, this.colStatus, this.colDefeitos });
      this.lista.ContextMenuStrip = this.menuLista;
      this.lista.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lista.EsticarUltimaColuna = false;
      this.lista.FullRowSelect = true;
      this.lista.HideSelection = false;
      this.lista.Location = new System.Drawing.Point(1, 1);
      this.lista.MultiSelect = false;
      this.lista.Name = "lista";
      this.lista.Size = new System.Drawing.Size(1158, 372);
      this.lista.TabIndex = 0;
      this.lista.SelectedIndexChanged += new System.EventHandler(this.lista_SelectedIndexChanged);
      this.lista.DoubleClick += new System.EventHandler(this.lista_DoubleClick);
      this.lista.Resize += new System.EventHandler(this.lista_Resize);
      //
      // colTarefa
      //
      this.colTarefa.Text = "Tarefa";
      this.colTarefa.Width = 110;
      //
      // colCliente
      //
      this.colCliente.Text = "Cliente";
      this.colCliente.Width = 80;
      //
      // colProjeto
      //
      this.colProjeto.Text = "Projeto";
      this.colProjeto.Width = 100;
      //
      // colTitulo
      //
      this.colTitulo.Text = "Título";
      this.colTitulo.Width = 150;
      //
      // colCenario
      //
      this.colCenario.Text = "Cenário";
      this.colCenario.Width = 160;
      //
      // colInicio
      //
      this.colInicio.Text = "Início";
      this.colInicio.Width = 140;
      //
      // colPrints
      //
      this.colPrints.Text = "Prints";
      this.colPrints.Width = 60;
      //
      // colResultado
      //
      this.colResultado.Text = "Resultado";
      this.colResultado.Width = 115;
      //
      // colStatus
      //
      this.colStatus.Text = "Status";
      this.colStatus.Width = 90;
      //
      // colDefeitos
      //
      this.colDefeitos.Text = "Defeitos";
      this.colDefeitos.Width = 75;
      //
      // menuLista
      //
      this.menuLista.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuListaRevisao, this.mnuListaRetomar, this.mnuListaNovoCenario, this.mnuListaGerar, this.mnuListaGerarTarefa, this.mnuListaDefeito, this.mnuListaAbrirDoc, this.mnuListaAbrirPasta, this.mnuListaExcluir });
      this.menuLista.Name = "menuLista";
      this.menuLista.Size = new System.Drawing.Size(211, 202);
      //
      // mnuListaRevisao
      //
      this.mnuListaRevisao.Name = "mnuListaRevisao";
      this.mnuListaRevisao.Size = new System.Drawing.Size(210, 22);
      this.mnuListaRevisao.Text = "Abrir revisão";
      this.mnuListaRevisao.Click += new System.EventHandler(this.btnRevisao_Click);
      //
      // mnuListaRetomar
      //
      this.mnuListaRetomar.Name = "mnuListaRetomar";
      this.mnuListaRetomar.Size = new System.Drawing.Size(210, 22);
      this.mnuListaRetomar.Text = "Evidenciar";
      this.mnuListaRetomar.Click += new System.EventHandler(this.btnRetomar_Click);
      //
      // mnuListaNovoCenario
      //
      this.mnuListaNovoCenario.Name = "mnuListaNovoCenario";
      this.mnuListaNovoCenario.Size = new System.Drawing.Size(210, 22);
      this.mnuListaNovoCenario.Text = "Novo cenário";
      this.mnuListaNovoCenario.Click += new System.EventHandler(this.btnNovoCenario_Click);
      //
      // mnuListaGerar
      //
      this.mnuListaGerar.Name = "mnuListaGerar";
      this.mnuListaGerar.Size = new System.Drawing.Size(210, 22);
      this.mnuListaGerar.Text = "Gerar documento";
      this.mnuListaGerar.Click += new System.EventHandler(this.mnuGerarEvidencia_Click);
      //
      // mnuListaGerarTarefa
      //
      this.mnuListaGerarTarefa.Name = "mnuListaGerarTarefa";
      this.mnuListaGerarTarefa.Size = new System.Drawing.Size(210, 22);
      this.mnuListaGerarTarefa.Text = "Gerar documento da tarefa";
      this.mnuListaGerarTarefa.Click += new System.EventHandler(this.mnuGerarTarefa_Click);
      //
      // mnuListaDefeito
      //
      this.mnuListaDefeito.Name = "mnuListaDefeito";
      this.mnuListaDefeito.Size = new System.Drawing.Size(210, 22);
      this.mnuListaDefeito.Text = "Registrar defeito";
      this.mnuListaDefeito.Click += new System.EventHandler(this.btnDefeito_Click);
      //
      // mnuListaAbrirDoc
      //
      this.mnuListaAbrirDoc.Name = "mnuListaAbrirDoc";
      this.mnuListaAbrirDoc.Size = new System.Drawing.Size(210, 22);
      this.mnuListaAbrirDoc.Text = "Abrir documento";
      this.mnuListaAbrirDoc.Click += new System.EventHandler(this.btnAbrirDoc_Click);
      //
      // mnuListaAbrirPasta
      //
      this.mnuListaAbrirPasta.Name = "mnuListaAbrirPasta";
      this.mnuListaAbrirPasta.Size = new System.Drawing.Size(210, 22);
      this.mnuListaAbrirPasta.Text = "Abrir pasta";
      this.mnuListaAbrirPasta.Click += new System.EventHandler(this.btnAbrirPasta_Click);
      //
      // mnuListaExcluir
      //
      this.mnuListaExcluir.Name = "mnuListaExcluir";
      this.mnuListaExcluir.Size = new System.Drawing.Size(210, 22);
      this.mnuListaExcluir.Text = "Excluir";
      this.mnuListaExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
      //
      // pnlFiltros
      //
      this.pnlFiltros.Controls.Add(this.flpBusca);
      this.pnlFiltros.Controls.Add(this.flpCombos);
      this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFiltros.Location = new System.Drawing.Point(20, 16);
      this.pnlFiltros.Name = "pnlFiltros";
      this.pnlFiltros.Size = new System.Drawing.Size(1160, 76);
      this.pnlFiltros.TabIndex = 1;
      //
      // flpBusca
      //
      this.flpBusca.Controls.Add(this.txtBusca);
      this.flpBusca.Controls.Add(this.chkAgrupar);
      this.flpBusca.Controls.Add(this.btnLimpar);
      this.flpBusca.Controls.Add(this.lblMostrando);
      this.flpBusca.Dock = System.Windows.Forms.DockStyle.Top;
      this.flpBusca.Location = new System.Drawing.Point(0, 36);
      this.flpBusca.Margin = new System.Windows.Forms.Padding(0);
      this.flpBusca.Name = "flpBusca";
      this.flpBusca.Size = new System.Drawing.Size(1160, 40);
      this.flpBusca.TabIndex = 1;
      this.flpBusca.WrapContents = false;
      //
      // txtBusca
      //
      this.txtBusca.Location = new System.Drawing.Point(0, 0);
      this.txtBusca.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
      this.txtBusca.Name = "txtBusca";
      this.txtBusca.PlaceholderText = "Buscar...";
      this.txtBusca.Size = new System.Drawing.Size(170, 28);
      this.txtBusca.TabIndex = 0;
      this.txtBusca.TextChanged += new System.EventHandler(this.txtBusca_TextChanged);
      //
      // chkAgrupar
      //
      this.chkAgrupar.AutoSize = true;
      this.chkAgrupar.Location = new System.Drawing.Point(184, 4);
      this.chkAgrupar.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
      this.chkAgrupar.Name = "chkAgrupar";
      this.chkAgrupar.Size = new System.Drawing.Size(189, 21);
      this.chkAgrupar.TabIndex = 1;
      this.chkAgrupar.Text = "Agrupar por cliente/projeto";
      this.chkAgrupar.UseVisualStyleBackColor = true;
      this.chkAgrupar.CheckedChanged += new System.EventHandler(this.chkAgrupar_CheckedChanged);
      //
      // btnLimpar
      //
      this.btnLimpar.Location = new System.Drawing.Point(387, 0);
      this.btnLimpar.Margin = new System.Windows.Forms.Padding(0);
      this.btnLimpar.Name = "btnLimpar";
      this.btnLimpar.Size = new System.Drawing.Size(66, 34);
      this.btnLimpar.TabIndex = 2;
      this.btnLimpar.Text = "Limpar";
      this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
      //
      // lblMostrando
      //
      this.lblMostrando.AutoSize = true;
      this.lblMostrando.Location = new System.Drawing.Point(467, 6);
      this.lblMostrando.Margin = new System.Windows.Forms.Padding(14, 6, 0, 0);
      this.lblMostrando.Name = "lblMostrando";
      this.lblMostrando.Size = new System.Drawing.Size(0, 17);
      this.lblMostrando.TabIndex = 3;
      //
      // flpCombos
      //
      this.flpCombos.Controls.Add(this.rotCliente);
      this.flpCombos.Controls.Add(this.cboCliente);
      this.flpCombos.Controls.Add(this.rotProjeto);
      this.flpCombos.Controls.Add(this.cboProjeto);
      this.flpCombos.Controls.Add(this.rotStatus);
      this.flpCombos.Controls.Add(this.cboStatus);
      this.flpCombos.Controls.Add(this.rotResultado);
      this.flpCombos.Controls.Add(this.cboResultado);
      this.flpCombos.Dock = System.Windows.Forms.DockStyle.Top;
      this.flpCombos.Location = new System.Drawing.Point(0, 0);
      this.flpCombos.Margin = new System.Windows.Forms.Padding(0);
      this.flpCombos.Name = "flpCombos";
      this.flpCombos.Size = new System.Drawing.Size(1160, 36);
      this.flpCombos.TabIndex = 0;
      this.flpCombos.WrapContents = false;
      //
      // rotCliente
      //
      this.rotCliente.AutoSize = true;
      this.rotCliente.Location = new System.Drawing.Point(0, 6);
      this.rotCliente.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
      this.rotCliente.Name = "rotCliente";
      this.rotCliente.Size = new System.Drawing.Size(46, 17);
      this.rotCliente.TabIndex = 0;
      this.rotCliente.Text = "Cliente";
      //
      // cboCliente
      //
      this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cboCliente.FormattingEnabled = true;
      this.cboCliente.Location = new System.Drawing.Point(52, 0);
      this.cboCliente.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
      this.cboCliente.Name = "cboCliente";
      this.cboCliente.Size = new System.Drawing.Size(170, 28);
      this.cboCliente.TabIndex = 1;
      this.cboCliente.SelectionChangeCommitted += new System.EventHandler(this.cboCliente_SelectionChangeCommitted);
      //
      // rotProjeto
      //
      this.rotProjeto.AutoSize = true;
      this.rotProjeto.Location = new System.Drawing.Point(236, 6);
      this.rotProjeto.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
      this.rotProjeto.Name = "rotProjeto";
      this.rotProjeto.Size = new System.Drawing.Size(46, 17);
      this.rotProjeto.TabIndex = 2;
      this.rotProjeto.Text = "Projeto";
      //
      // cboProjeto
      //
      this.cboProjeto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cboProjeto.FormattingEnabled = true;
      this.cboProjeto.Location = new System.Drawing.Point(288, 0);
      this.cboProjeto.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
      this.cboProjeto.Name = "cboProjeto";
      this.cboProjeto.Size = new System.Drawing.Size(170, 28);
      this.cboProjeto.TabIndex = 3;
      this.cboProjeto.SelectionChangeCommitted += new System.EventHandler(this.cboProjeto_SelectionChangeCommitted);
      //
      // rotStatus
      //
      this.rotStatus.AutoSize = true;
      this.rotStatus.Location = new System.Drawing.Point(472, 6);
      this.rotStatus.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
      this.rotStatus.Name = "rotStatus";
      this.rotStatus.Size = new System.Drawing.Size(40, 17);
      this.rotStatus.TabIndex = 4;
      this.rotStatus.Text = "Status";
      //
      // cboStatus
      //
      this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cboStatus.FormattingEnabled = true;
      this.cboStatus.Location = new System.Drawing.Point(518, 0);
      this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
      this.cboStatus.Name = "cboStatus";
      this.cboStatus.Size = new System.Drawing.Size(150, 28);
      this.cboStatus.TabIndex = 5;
      this.cboStatus.SelectionChangeCommitted += new System.EventHandler(this.cboStatus_SelectionChangeCommitted);
      //
      // rotResultado
      //
      this.rotResultado.AutoSize = true;
      this.rotResultado.Location = new System.Drawing.Point(682, 6);
      this.rotResultado.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
      this.rotResultado.Name = "rotResultado";
      this.rotResultado.Size = new System.Drawing.Size(60, 17);
      this.rotResultado.TabIndex = 6;
      this.rotResultado.Text = "Resultado";
      //
      // cboResultado
      //
      this.cboResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cboResultado.FormattingEnabled = true;
      this.cboResultado.Location = new System.Drawing.Point(748, 0);
      this.cboResultado.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
      this.cboResultado.Name = "cboResultado";
      this.cboResultado.Size = new System.Drawing.Size(120, 28);
      this.cboResultado.TabIndex = 7;
      this.cboResultado.SelectionChangeCommitted += new System.EventHandler(this.cboResultado_SelectionChangeCommitted);
      //
      // pnlRodape
      //
      this.pnlRodape.BordaEmCima = true;
      this.pnlRodape.Controls.Add(this.flpAcoes);
      this.pnlRodape.Controls.Add(this.flpAcoesPerigo);
      this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlRodape.Location = new System.Drawing.Point(0, 558);
      this.pnlRodape.Name = "pnlRodape";
      this.pnlRodape.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
      this.pnlRodape.Size = new System.Drawing.Size(1200, 62);
      this.pnlRodape.TabIndex = 1;
      //
      // flpAcoes
      //
      this.flpAcoes.BackColor = System.Drawing.Color.White;
      this.flpAcoes.Controls.Add(this.btnRevisao);
      this.flpAcoes.Controls.Add(this.btnRetomar);
      this.flpAcoes.Controls.Add(this.btnNovoCenario);
      this.flpAcoes.Controls.Add(this.btnGerar);
      this.flpAcoes.Controls.Add(this.btnAbrirDoc);
      this.flpAcoes.Controls.Add(this.btnAbrirPasta);
      this.flpAcoes.Dock = System.Windows.Forms.DockStyle.Fill;
      this.flpAcoes.Location = new System.Drawing.Point(20, 14);
      this.flpAcoes.Name = "flpAcoes";
      this.flpAcoes.Size = new System.Drawing.Size(1087, 48);
      this.flpAcoes.TabIndex = 0;
      this.flpAcoes.WrapContents = false;
      //
      // btnRevisao
      //
      this.btnRevisao.Location = new System.Drawing.Point(0, 0);
      this.btnRevisao.Name = "btnRevisao";
      this.btnRevisao.Size = new System.Drawing.Size(120, 34);
      this.btnRevisao.TabIndex = 0;
      this.btnRevisao.Text = "Abrir revisão";
      this.btnRevisao.Click += new System.EventHandler(this.btnRevisao_Click);
      //
      // btnRetomar
      //
      this.btnRetomar.Location = new System.Drawing.Point(128, 0);
      this.btnRetomar.Name = "btnRetomar";
      this.btnRetomar.Size = new System.Drawing.Size(90, 34);
      this.btnRetomar.TabIndex = 1;
      this.btnRetomar.Text = "Evidenciar";
      this.btnRetomar.Click += new System.EventHandler(this.btnRetomar_Click);
      //
      // btnNovoCenario
      //
      this.btnNovoCenario.Location = new System.Drawing.Point(226, 0);
      this.btnNovoCenario.Name = "btnNovoCenario";
      this.btnNovoCenario.Size = new System.Drawing.Size(120, 34);
      this.btnNovoCenario.TabIndex = 2;
      this.btnNovoCenario.Text = "Novo cenário";
      this.btnNovoCenario.Click += new System.EventHandler(this.btnNovoCenario_Click);
      //
      // btnGerar
      //
      this.btnGerar.Location = new System.Drawing.Point(354, 0);
      this.btnGerar.Name = "btnGerar";
      this.btnGerar.Size = new System.Drawing.Size(150, 34);
      this.btnGerar.TabIndex = 3;
      this.btnGerar.Text = "Gerar documento ▾";
      this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
      //
      // btnAbrirDoc
      //
      this.btnAbrirDoc.Location = new System.Drawing.Point(512, 0);
      this.btnAbrirDoc.Name = "btnAbrirDoc";
      this.btnAbrirDoc.Size = new System.Drawing.Size(140, 34);
      this.btnAbrirDoc.TabIndex = 4;
      this.btnAbrirDoc.Text = "Abrir documento";
      this.btnAbrirDoc.Click += new System.EventHandler(this.btnAbrirDoc_Click);
      //
      // btnAbrirPasta
      //
      this.btnAbrirPasta.Location = new System.Drawing.Point(660, 0);
      this.btnAbrirPasta.Name = "btnAbrirPasta";
      this.btnAbrirPasta.Size = new System.Drawing.Size(110, 34);
      this.btnAbrirPasta.TabIndex = 5;
      this.btnAbrirPasta.Text = "Abrir pasta";
      this.btnAbrirPasta.Click += new System.EventHandler(this.btnAbrirPasta_Click);
      //
      // flpAcoesPerigo
      //
      this.flpAcoesPerigo.AutoSize = true;
      this.flpAcoesPerigo.BackColor = System.Drawing.Color.White;
      this.flpAcoesPerigo.Controls.Add(this.btnExcluir);
      this.flpAcoesPerigo.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpAcoesPerigo.Location = new System.Drawing.Point(1107, 14);
      this.flpAcoesPerigo.Name = "flpAcoesPerigo";
      this.flpAcoesPerigo.Size = new System.Drawing.Size(73, 48);
      this.flpAcoesPerigo.TabIndex = 1;
      this.flpAcoesPerigo.WrapContents = false;
      //
      // btnExcluir
      //
      this.btnExcluir.Location = new System.Drawing.Point(0, 0);
      this.btnExcluir.Margin = new System.Windows.Forms.Padding(0);
      this.btnExcluir.Name = "btnExcluir";
      this.btnExcluir.Size = new System.Drawing.Size(73, 34);
      this.btnExcluir.TabIndex = 0;
      this.btnExcluir.Text = "Excluir";
      this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
      //
      // pnlCabecalho
      //
      this.pnlCabecalho.Controls.Add(this.lblTitulo);
      this.pnlCabecalho.Controls.Add(this.lblSubtitulo);
      this.pnlCabecalho.Controls.Add(this.flpBotoesTopo);
      this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlCabecalho.Location = new System.Drawing.Point(0, 0);
      this.pnlCabecalho.Name = "pnlCabecalho";
      this.pnlCabecalho.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
      this.pnlCabecalho.Size = new System.Drawing.Size(1200, 76);
      this.pnlCabecalho.TabIndex = 2;
      //
      // lblTitulo
      //
      this.lblTitulo.AutoSize = true;
      this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblTitulo.Location = new System.Drawing.Point(18, 12);
      this.lblTitulo.Name = "lblTitulo";
      this.lblTitulo.Size = new System.Drawing.Size(179, 28);
      this.lblTitulo.TabIndex = 0;
      this.lblTitulo.Text = "Evidências de teste";
      //
      // lblSubtitulo
      //
      this.lblSubtitulo.AutoSize = true;
      this.lblSubtitulo.Location = new System.Drawing.Point(21, 44);
      this.lblSubtitulo.Name = "lblSubtitulo";
      this.lblSubtitulo.Size = new System.Drawing.Size(0, 17);
      this.lblSubtitulo.TabIndex = 1;
      //
      // flpBotoesTopo
      //
      this.flpBotoesTopo.AutoSize = true;
      this.flpBotoesTopo.BackColor = System.Drawing.Color.White;
      this.flpBotoesTopo.Controls.Add(this.btnDefeito);
      this.flpBotoesTopo.Controls.Add(this.btnClientes);
      this.flpBotoesTopo.Controls.Add(this.btnConfig);
      this.flpBotoesTopo.Controls.Add(this.btnNova);
      this.flpBotoesTopo.Dock = System.Windows.Forms.DockStyle.Right;
      this.flpBotoesTopo.Location = new System.Drawing.Point(647, 0);
      this.flpBotoesTopo.Name = "flpBotoesTopo";
      this.flpBotoesTopo.Padding = new System.Windows.Forms.Padding(0, 21, 0, 0);
      this.flpBotoesTopo.Size = new System.Drawing.Size(533, 76);
      this.flpBotoesTopo.TabIndex = 2;
      this.flpBotoesTopo.WrapContents = false;
      //
      // btnDefeito
      //
      this.btnDefeito.Location = new System.Drawing.Point(0, 21);
      this.btnDefeito.Name = "btnDefeito";
      this.btnDefeito.Size = new System.Drawing.Size(130, 34);
      this.btnDefeito.TabIndex = 0;
      this.btnDefeito.Text = "Registrar defeito";
      this.btnDefeito.Click += new System.EventHandler(this.btnDefeito_Click);
      //
      // btnClientes
      //
      this.btnClientes.Location = new System.Drawing.Point(138, 21);
      this.btnClientes.Name = "btnClientes";
      this.btnClientes.Size = new System.Drawing.Size(90, 34);
      this.btnClientes.TabIndex = 1;
      this.btnClientes.Text = "Clientes";
      this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
      //
      // btnConfig
      //
      this.btnConfig.Location = new System.Drawing.Point(236, 21);
      this.btnConfig.Name = "btnConfig";
      this.btnConfig.Size = new System.Drawing.Size(120, 34);
      this.btnConfig.TabIndex = 2;
      this.btnConfig.Text = "Configurações";
      this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
      //
      // btnNova
      //
      this.btnNova.Location = new System.Drawing.Point(364, 21);
      this.btnNova.Margin = new System.Windows.Forms.Padding(0);
      this.btnNova.Name = "btnNova";
      this.btnNova.Size = new System.Drawing.Size(169, 34);
      this.btnNova.TabIndex = 3;
      this.btnNova.Text = "+ Nova evidência";
      this.btnNova.Click += new System.EventHandler(this.btnNova_Click);
      //
      // menuGerar
      //
      this.menuGerar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuGerarEvidencia, this.mnuGerarTarefa });
      this.menuGerar.Name = "menuGerar";
      this.menuGerar.Size = new System.Drawing.Size(289, 48);
      //
      // mnuGerarEvidencia
      //
      this.mnuGerarEvidencia.Name = "mnuGerarEvidencia";
      this.mnuGerarEvidencia.Size = new System.Drawing.Size(288, 22);
      this.mnuGerarEvidencia.Text = "Documento desta evidência";
      this.mnuGerarEvidencia.Click += new System.EventHandler(this.mnuGerarEvidencia_Click);
      //
      // mnuGerarTarefa
      //
      this.mnuGerarTarefa.Name = "mnuGerarTarefa";
      this.mnuGerarTarefa.Size = new System.Drawing.Size(288, 22);
      this.mnuGerarTarefa.Text = "Documento da tarefa (vários cenários)...";
      this.mnuGerarTarefa.Click += new System.EventHandler(this.mnuGerarTarefa_Click);
      //
      // timerBusca
      //
      this.timerBusca.Interval = 300;
      this.timerBusca.Tick += new System.EventHandler(this.timerBusca_Tick);
      //
      // MainForm
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
      this.ClientSize = new System.Drawing.Size(1200, 620);
      this.Controls.Add(this.pnlCorpo);
      this.Controls.Add(this.pnlRodape);
      this.Controls.Add(this.pnlCabecalho);
      this.MinimumSize = new System.Drawing.Size(760, 440);
      this.Name = "MainForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Evidência de Teste";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
      this.Shown += new System.EventHandler(this.MainForm_Shown);
      this.VisibleChanged += new System.EventHandler(this.MainForm_VisibleChanged);
      this.pnlCorpo.ResumeLayout(false);
      this.crtLista.ResumeLayout(false);
      this.menuLista.ResumeLayout(false);
      this.pnlFiltros.ResumeLayout(false);
      this.flpBusca.ResumeLayout(false);
      this.flpBusca.PerformLayout();
      this.flpCombos.ResumeLayout(false);
      this.flpCombos.PerformLayout();
      this.pnlRodape.ResumeLayout(false);
      this.pnlRodape.PerformLayout();
      this.flpAcoes.ResumeLayout(false);
      this.flpAcoesPerigo.ResumeLayout(false);
      this.pnlCabecalho.ResumeLayout(false);
      this.pnlCabecalho.PerformLayout();
      this.flpBotoesTopo.ResumeLayout(false);
      this.menuGerar.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlCorpo;
    private AppsCm.Visual.Cartao crtLista;
    private AppsCm.Visual.RotuloSecundario lblVazio;
    private AppsCm.Visual.ListaTema lista;
    private System.Windows.Forms.ColumnHeader colTarefa;
    private System.Windows.Forms.ColumnHeader colCliente;
    private System.Windows.Forms.ColumnHeader colProjeto;
    private System.Windows.Forms.ColumnHeader colTitulo;
    private System.Windows.Forms.ColumnHeader colCenario;
    private System.Windows.Forms.ColumnHeader colInicio;
    private System.Windows.Forms.ColumnHeader colPrints;
    private System.Windows.Forms.ColumnHeader colResultado;
    private System.Windows.Forms.ColumnHeader colStatus;
    private System.Windows.Forms.ColumnHeader colDefeitos;
    private System.Windows.Forms.ContextMenuStrip menuLista;
    private System.Windows.Forms.ToolStripMenuItem mnuListaRevisao;
    private System.Windows.Forms.ToolStripMenuItem mnuListaRetomar;
    private System.Windows.Forms.ToolStripMenuItem mnuListaNovoCenario;
    private System.Windows.Forms.ToolStripMenuItem mnuListaGerar;
    private System.Windows.Forms.ToolStripMenuItem mnuListaGerarTarefa;
    private System.Windows.Forms.ToolStripMenuItem mnuListaDefeito;
    private System.Windows.Forms.ToolStripMenuItem mnuListaAbrirDoc;
    private System.Windows.Forms.ToolStripMenuItem mnuListaAbrirPasta;
    private System.Windows.Forms.ToolStripMenuItem mnuListaExcluir;
    private System.Windows.Forms.Panel pnlFiltros;
    private System.Windows.Forms.FlowLayoutPanel flpBusca;
    private AppsCm.Visual.CampoTexto txtBusca;
    private System.Windows.Forms.CheckBox chkAgrupar;
    private AppsCm.Visual.BotaoSecundario btnLimpar;
    private AppsCm.Visual.RotuloSecundario lblMostrando;
    private System.Windows.Forms.FlowLayoutPanel flpCombos;
    private AppsCm.Visual.RotuloSecundario rotCliente;
    private AppsCm.Visual.CampoCombo cboCliente;
    private AppsCm.Visual.RotuloSecundario rotProjeto;
    private AppsCm.Visual.CampoCombo cboProjeto;
    private AppsCm.Visual.RotuloSecundario rotStatus;
    private AppsCm.Visual.CampoCombo cboStatus;
    private AppsCm.Visual.RotuloSecundario rotResultado;
    private AppsCm.Visual.CampoCombo cboResultado;
    private AppsCm.Visual.FaixaComBorda pnlRodape;
    private System.Windows.Forms.FlowLayoutPanel flpAcoes;
    private AppsCm.Visual.BotaoSecundario btnRevisao;
    private AppsCm.Visual.BotaoSecundario btnRetomar;
    private AppsCm.Visual.BotaoSecundario btnNovoCenario;
    private AppsCm.Visual.BotaoSecundario btnGerar;
    private AppsCm.Visual.BotaoSecundario btnAbrirDoc;
    private AppsCm.Visual.BotaoSecundario btnAbrirPasta;
    private System.Windows.Forms.FlowLayoutPanel flpAcoesPerigo;
    private AppsCm.Visual.BotaoPerigo btnExcluir;
    private AppsCm.Visual.FaixaComBorda pnlCabecalho;
    private System.Windows.Forms.Label lblTitulo;
    private AppsCm.Visual.RotuloSecundario lblSubtitulo;
    private System.Windows.Forms.FlowLayoutPanel flpBotoesTopo;
    private AppsCm.Visual.BotaoSecundario btnDefeito;
    private AppsCm.Visual.BotaoSecundario btnClientes;
    private AppsCm.Visual.BotaoSecundario btnConfig;
    private AppsCm.Visual.BotaoPrimario btnNova;
    private System.Windows.Forms.ContextMenuStrip menuGerar;
    private System.Windows.Forms.ToolStripMenuItem mnuGerarEvidencia;
    private System.Windows.Forms.ToolStripMenuItem mnuGerarTarefa;
    private System.Windows.Forms.Timer timerBusca;
  }
}
