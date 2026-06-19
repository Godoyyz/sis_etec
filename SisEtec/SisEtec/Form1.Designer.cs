namespace SisEtec
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            fornecedoresToolStripMenuItem = new ToolStripMenuItem();
            movimentaçõesToolStripMenuItem = new ToolStripMenuItem();
            entradaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            saídaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            relaToolStripMenuItem = new ToolStripMenuItem();
            cleintesToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem1 = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            utilitáriosToolStripMenuItem = new ToolStripMenuItem();
            blocoDeNotasToolStripMenuItem = new ToolStripMenuItem();
            calculadoraToolStripMenuItem = new ToolStripMenuItem();
            catálogoDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            cotaçãoDeMoedaToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            suporteToolStripMenuItem = new ToolStripMenuItem();
            vídeosToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            STstatus = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            SLDataHora = new ToolStripStatusLabel();
            SLUsuario = new ToolStripStatusLabel();
            SLComputador = new ToolStripStatusLabel();
            DataHora = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            STstatus.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, movimentaçõesToolStripMenuItem, relaToolStripMenuItem, utilitáriosToolStripMenuItem, ajudaToolStripMenuItem, sairToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(857, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usuariosToolStripMenuItem, clientesToolStripMenuItem, produtosToolStripMenuItem, fornecedoresToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(107, 29);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(221, 34);
            usuariosToolStripMenuItem.Text = "Usuarios";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(221, 34);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(221, 34);
            produtosToolStripMenuItem.Text = "Produtos";
            // 
            // fornecedoresToolStripMenuItem
            // 
            fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            fornecedoresToolStripMenuItem.Size = new Size(221, 34);
            fornecedoresToolStripMenuItem.Text = "Fornecedores";
            // 
            // movimentaçõesToolStripMenuItem
            // 
            movimentaçõesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { entradaDeProdutosToolStripMenuItem, saídaDeProdutosToolStripMenuItem });
            movimentaçõesToolStripMenuItem.Name = "movimentaçõesToolStripMenuItem";
            movimentaçõesToolStripMenuItem.Size = new Size(154, 29);
            movimentaçõesToolStripMenuItem.Text = "Movimentações";
            // 
            // entradaDeProdutosToolStripMenuItem
            // 
            entradaDeProdutosToolStripMenuItem.Name = "entradaDeProdutosToolStripMenuItem";
            entradaDeProdutosToolStripMenuItem.Size = new Size(277, 34);
            entradaDeProdutosToolStripMenuItem.Text = "Entrada de Produtos";
            // 
            // saídaDeProdutosToolStripMenuItem
            // 
            saídaDeProdutosToolStripMenuItem.Name = "saídaDeProdutosToolStripMenuItem";
            saídaDeProdutosToolStripMenuItem.Size = new Size(277, 34);
            saídaDeProdutosToolStripMenuItem.Text = "Saída de produtos";
            // 
            // relaToolStripMenuItem
            // 
            relaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cleintesToolStripMenuItem, produtosToolStripMenuItem1, vendasToolStripMenuItem });
            relaToolStripMenuItem.Name = "relaToolStripMenuItem";
            relaToolStripMenuItem.Size = new Size(106, 29);
            relaToolStripMenuItem.Text = "Relatórios";
            // 
            // cleintesToolStripMenuItem
            // 
            cleintesToolStripMenuItem.Name = "cleintesToolStripMenuItem";
            cleintesToolStripMenuItem.Size = new Size(187, 34);
            cleintesToolStripMenuItem.Text = "Cleintes";
            // 
            // produtosToolStripMenuItem1
            // 
            produtosToolStripMenuItem1.Name = "produtosToolStripMenuItem1";
            produtosToolStripMenuItem1.Size = new Size(187, 34);
            produtosToolStripMenuItem1.Text = "Produtos";
            // 
            // vendasToolStripMenuItem
            // 
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(187, 34);
            vendasToolStripMenuItem.Text = "Vendas";
            // 
            // utilitáriosToolStripMenuItem
            // 
            utilitáriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { blocoDeNotasToolStripMenuItem, calculadoraToolStripMenuItem, catálogoDeProdutosToolStripMenuItem, cotaçãoDeMoedaToolStripMenuItem });
            utilitáriosToolStripMenuItem.Name = "utilitáriosToolStripMenuItem";
            utilitáriosToolStripMenuItem.Size = new Size(102, 29);
            utilitáriosToolStripMenuItem.Text = "Utilitários";
            // 
            // blocoDeNotasToolStripMenuItem
            // 
            blocoDeNotasToolStripMenuItem.Name = "blocoDeNotasToolStripMenuItem";
            blocoDeNotasToolStripMenuItem.Size = new Size(289, 34);
            blocoDeNotasToolStripMenuItem.Text = "Bloco de Notas";
            blocoDeNotasToolStripMenuItem.Click += blocoDeNotasToolStripMenuItem_Click;
            // 
            // calculadoraToolStripMenuItem
            // 
            calculadoraToolStripMenuItem.Name = "calculadoraToolStripMenuItem";
            calculadoraToolStripMenuItem.Size = new Size(289, 34);
            calculadoraToolStripMenuItem.Text = "Calculadora";
            calculadoraToolStripMenuItem.Click += calculadoraToolStripMenuItem_Click;
            // 
            // catálogoDeProdutosToolStripMenuItem
            // 
            catálogoDeProdutosToolStripMenuItem.Name = "catálogoDeProdutosToolStripMenuItem";
            catálogoDeProdutosToolStripMenuItem.Size = new Size(289, 34);
            catálogoDeProdutosToolStripMenuItem.Text = "Catálogo de Produtos";
            catálogoDeProdutosToolStripMenuItem.Click += catálogoDeProdutosToolStripMenuItem_Click;
            // 
            // cotaçãoDeMoedaToolStripMenuItem
            // 
            cotaçãoDeMoedaToolStripMenuItem.Name = "cotaçãoDeMoedaToolStripMenuItem";
            cotaçãoDeMoedaToolStripMenuItem.Size = new Size(289, 34);
            cotaçãoDeMoedaToolStripMenuItem.Text = "Cotação de Moeda";
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { suporteToolStripMenuItem, vídeosToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(74, 29);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // suporteToolStripMenuItem
            // 
            suporteToolStripMenuItem.Name = "suporteToolStripMenuItem";
            suporteToolStripMenuItem.Size = new Size(177, 34);
            suporteToolStripMenuItem.Text = "Suporte";
            // 
            // vídeosToolStripMenuItem
            // 
            vídeosToolStripMenuItem.Name = "vídeosToolStripMenuItem";
            vídeosToolStripMenuItem.Size = new Size(177, 34);
            vídeosToolStripMenuItem.Text = "Vídeos";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(57, 29);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // STstatus
            // 
            STstatus.ImageScalingSize = new Size(24, 24);
            STstatus.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, SLDataHora, SLUsuario, SLComputador });
            STstatus.Location = new Point(0, 442);
            STstatus.Name = "STstatus";
            STstatus.Size = new Size(857, 32);
            STstatus.TabIndex = 3;
            STstatus.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 25);
            // 
            // SLDataHora
            // 
            SLDataHora.Name = "SLDataHora";
            SLDataHora.Size = new Size(0, 25);
            SLDataHora.Click += toolStripStatusLabel2_Click;
            // 
            // SLUsuario
            // 
            SLUsuario.Name = "SLUsuario";
            SLUsuario.Size = new Size(0, 25);
            // 
            // SLComputador
            // 
            SLComputador.Name = "SLComputador";
            SLComputador.Size = new Size(179, 25);
            SLComputador.Text = "toolStripStatusLabel2";
            // 
            // DataHora
            // 
            DataHora.Enabled = true;
            DataHora.Interval = 1000;
            DataHora.Tick += DataHora_Tick;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(857, 474);
            Controls.Add(STstatus);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Principal";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            STstatus.ResumeLayout(false);
            STstatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripMenuItem movimentaçõesToolStripMenuItem;
        private ToolStripMenuItem entradaDeProdutosToolStripMenuItem;
        private ToolStripMenuItem saídaDeProdutosToolStripMenuItem;
        private ToolStripMenuItem relaToolStripMenuItem;
        private ToolStripMenuItem cleintesToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem1;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem utilitáriosToolStripMenuItem;
        private ToolStripMenuItem blocoDeNotasToolStripMenuItem;
        private ToolStripMenuItem calculadoraToolStripMenuItem;
        private ToolStripMenuItem catálogoDeProdutosToolStripMenuItem;
        private ToolStripMenuItem cotaçãoDeMoedaToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem suporteToolStripMenuItem;
        private ToolStripMenuItem vídeosToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private StatusStrip STstatus;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel SLDataHora;
        private ToolStripStatusLabel SLUsuario;
        private System.Windows.Forms.Timer DataHora;
        private ToolStripStatusLabel SLComputador;
    }
}
