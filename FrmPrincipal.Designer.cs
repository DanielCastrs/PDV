namespace Estudio_Ribeiro
{
    partial class frmPrincipal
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
            menuPrincipal = new MenuStrip();
            MenuCadastro = new ToolStripMenuItem();
            Menufuncionarios = new ToolStripMenuItem();
            MenuClientes = new ToolStripMenuItem();
            MenuUsuários = new ToolStripMenuItem();
            MenuCargos = new ToolStripMenuItem();
            MenuFornecedor = new ToolStripMenuItem();
            MenuProduto = new ToolStripMenuItem();
            MenuProdutos = new ToolStripMenuItem();
            MenuEstoque = new ToolStripMenuItem();
            MenuMovimentacoes = new ToolStripMenuItem();
            MenuFluxo = new ToolStripMenuItem();
            MenuLancarVenda = new ToolStripMenuItem();
            MenuEntradasSaidas = new ToolStripMenuItem();
            MenuDespesas = new ToolStripMenuItem();
            MenuRelatorio = new ToolStripMenuItem();
            MenuRelatorioProdutos = new ToolStripMenuItem();
            MenuVendas = new ToolStripMenuItem();
            MenuMovimentos = new ToolStripMenuItem();
            MenuRelatorioEntradaSaída = new ToolStripMenuItem();
            MenuRelatorioDespesas = new ToolStripMenuItem();
            MenuSair = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.Items.AddRange(new ToolStripItem[] { MenuCadastro, MenuProduto, MenuMovimentacoes, MenuRelatorio, MenuSair });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1190, 24);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "Menu Principal";
            // 
            // MenuCadastro
            // 
            MenuCadastro.DropDownItems.AddRange(new ToolStripItem[] { Menufuncionarios, MenuClientes, MenuUsuários, MenuCargos, MenuFornecedor });
            MenuCadastro.Name = "MenuCadastro";
            MenuCadastro.Size = new Size(66, 20);
            MenuCadastro.Text = "Cadastro";
            // 
            // Menufuncionarios
            // 
            Menufuncionarios.Name = "Menufuncionarios";
            Menufuncionarios.Size = new Size(180, 22);
            Menufuncionarios.Text = "Funcionários";
            Menufuncionarios.Click += this.Menufuncionarios_Click;
            // 
            // MenuClientes
            // 
            MenuClientes.Name = "MenuClientes";
            MenuClientes.Size = new Size(180, 22);
            MenuClientes.Text = "Clientes";
            // 
            // MenuUsuários
            // 
            MenuUsuários.Name = "MenuUsuários";
            MenuUsuários.Size = new Size(180, 22);
            MenuUsuários.Text = "Usuários";
            // 
            // MenuCargos
            // 
            MenuCargos.Name = "MenuCargos";
            MenuCargos.Size = new Size(180, 22);
            MenuCargos.Text = "Cargos";
            // 
            // MenuFornecedor
            // 
            MenuFornecedor.Name = "MenuFornecedor";
            MenuFornecedor.Size = new Size(180, 22);
            MenuFornecedor.Text = "Fornecedor";
            // 
            // MenuProduto
            // 
            MenuProduto.DropDownItems.AddRange(new ToolStripItem[] { MenuProdutos, MenuEstoque });
            MenuProduto.Name = "MenuProduto";
            MenuProduto.Size = new Size(62, 20);
            MenuProduto.Text = "Produto";
            // 
            // MenuProdutos
            // 
            MenuProdutos.Name = "MenuProdutos";
            MenuProdutos.Size = new Size(122, 22);
            MenuProdutos.Text = "Produtos";
            // 
            // MenuEstoque
            // 
            MenuEstoque.Name = "MenuEstoque";
            MenuEstoque.Size = new Size(122, 22);
            MenuEstoque.Text = "Estoque";
            // 
            // MenuMovimentacoes
            // 
            MenuMovimentacoes.DropDownItems.AddRange(new ToolStripItem[] { MenuFluxo, MenuLancarVenda, MenuEntradasSaidas, MenuDespesas });
            MenuMovimentacoes.Name = "MenuMovimentacoes";
            MenuMovimentacoes.Size = new Size(104, 20);
            MenuMovimentacoes.Text = "Movimentações";
            // 
            // MenuFluxo
            // 
            MenuFluxo.Name = "MenuFluxo";
            MenuFluxo.Size = new Size(163, 22);
            MenuFluxo.Text = "Fluxo caixa";
            // 
            // MenuLancarVenda
            // 
            MenuLancarVenda.Name = "MenuLancarVenda";
            MenuLancarVenda.Size = new Size(163, 22);
            MenuLancarVenda.Text = "Lançar Venda";
            // 
            // MenuEntradasSaidas
            // 
            MenuEntradasSaidas.Name = "MenuEntradasSaidas";
            MenuEntradasSaidas.Size = new Size(163, 22);
            MenuEntradasSaidas.Text = "Entradas / Saídas";
            // 
            // MenuDespesas
            // 
            MenuDespesas.Name = "MenuDespesas";
            MenuDespesas.Size = new Size(163, 22);
            MenuDespesas.Text = "Despesas";
            // 
            // MenuRelatorio
            // 
            MenuRelatorio.DropDownItems.AddRange(new ToolStripItem[] { MenuRelatorioProdutos, MenuVendas, MenuMovimentos, MenuRelatorioEntradaSaída, MenuRelatorioDespesas });
            MenuRelatorio.Name = "MenuRelatorio";
            MenuRelatorio.Size = new Size(66, 20);
            MenuRelatorio.Text = "Relatório";
            // 
            // MenuRelatorioProdutos
            // 
            MenuRelatorioProdutos.Name = "MenuRelatorioProdutos";
            MenuRelatorioProdutos.Size = new Size(153, 22);
            MenuRelatorioProdutos.Text = "Produtos";
            // 
            // MenuVendas
            // 
            MenuVendas.Name = "MenuVendas";
            MenuVendas.Size = new Size(153, 22);
            MenuVendas.Text = "Vendas";
            // 
            // MenuMovimentos
            // 
            MenuMovimentos.Name = "MenuMovimentos";
            MenuMovimentos.Size = new Size(153, 22);
            MenuMovimentos.Text = "Movimentos";
            // 
            // MenuRelatorioEntradaSaída
            // 
            MenuRelatorioEntradaSaída.Name = "MenuRelatorioEntradaSaída";
            MenuRelatorioEntradaSaída.Size = new Size(153, 22);
            MenuRelatorioEntradaSaída.Text = "Entrada / Saída";
            // 
            // MenuRelatorioDespesas
            // 
            MenuRelatorioDespesas.Name = "MenuRelatorioDespesas";
            MenuRelatorioDespesas.Size = new Size(153, 22);
            MenuRelatorioDespesas.Text = "Despesas";
            // 
            // MenuSair
            // 
            MenuSair.Name = "MenuSair";
            MenuSair.Size = new Size(38, 20);
            MenuSair.Text = "Sair";
            MenuSair.Click += MenuSair_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 721);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            Name = "frmPrincipal";
            Text = "Home";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem MenuCadastro;
        private ToolStripMenuItem MenuProduto;
        private ToolStripMenuItem MenuMovimentacoes;
        private ToolStripMenuItem MenuRelatorio;
        private ToolStripMenuItem MenuSair;
        private ToolStripMenuItem Menufuncionarios;
        private ToolStripMenuItem MenuClientes;
        private ToolStripMenuItem MenuUsuários;
        private ToolStripMenuItem MenuCargos;
        private ToolStripMenuItem MenuFornecedor;
        private ToolStripMenuItem MenuProdutos;
        private ToolStripMenuItem MenuEstoque;
        private ToolStripMenuItem MenuFluxo;
        private ToolStripMenuItem MenuLancarVenda;
        private ToolStripMenuItem MenuEntradasSaidas;
        private ToolStripMenuItem MenuDespesas;
        private ToolStripMenuItem MenuRelatorioProdutos;
        private ToolStripMenuItem MenuVendas;
        private ToolStripMenuItem MenuMovimentos;
        private ToolStripMenuItem MenuRelatorioEntradaSaída;
        private ToolStripMenuItem MenuRelatorioDespesas;
    }
}
