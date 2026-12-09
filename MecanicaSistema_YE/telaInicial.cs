using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecanicaSistema_YE
{
    public partial class telaInicial : Form
    {
        private void btnClientes_Click(object sender, EventArgs e)
        {
                //instanciar a outra tela a ser aberta
               telaInicial menu = new telaInicial();

                //ocultar a tela de login
               this.Hide();

                //abrir a tela inicial, o menu
               menu.ShowDialog();


            }
        public telaInicial()
        {
            InitializeComponent();
        }

        private void telaInicial_Load(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void btnAjuda_Click(object sender, EventArgs e)
        {

        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sobre Sobre = new Sobre();
            this.Hide();
            Sobre.ShowDialog();
        }
    }
}
