using System.Diagnostics;

namespace SisEtec
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void blocoDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void catálogoDeProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string navegador = "\"C:\\Program Files\\Internet Explorer\\iexplore.exe\"";
            string url = "https://www.youtube.com/@etecdanstaquaritinga8806";
            Process.Start(navegador, url);
        }

        private void toolStripStatusLabel2_Click(object sender, EventArgs e)
        {

        }

        private void DataHora_Tick(object sender, EventArgs e)
        {
            DateTime DataHora = DateTime.Now;

            SLDataHora.Text = DataHora.ToString();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            string usuario = Environment.UserName;
            SLUsuario.Text = "Usuário Logado: " + usuario.ToString();

            string computador = Environment.MachineName;

            SLComputador.Text = "Computador: " + computador;
        }
    }
}
