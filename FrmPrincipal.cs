namespace Estudio_Ribeiro
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

       private void MenuSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Menufuncionarios_Click(object sender, EventArgs e)
        {
            cadastro.FrmCadastro frm = new cadastro.FrmCadastro();
            frm.ShowDialog();
        }
    }
}
