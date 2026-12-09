namespace LoginComHora
{
    public partial class LoginMagnata : Form
    {
        public LoginMagnata()
        {
            InitializeComponent();
        }

        private int tentativas = 0;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnsenha_Click(object sender, EventArgs e)
        {
            if (txt2.PasswordChar == '*')
            { 
                txt2.PasswordChar = '\0';
            }

            else
            {
                txt2.PasswordChar = '*';
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (tentativas >= 3)
            {
                MessageBox.Show("acesso bloqueado");
                btn1.Enabled = false;
            }

            else if (txt1.Text == "Ronaldinho" && txt2.Text == "QueroCafe")
            {
                HorarioMagnata TelaPrincipal = new HorarioMagnata();
                TelaPrincipal.Show();
                this.Hide();
            }
            
            else if (txt1.Text != "Ronaldinho")
            {
                MessageBox.Show("VOCÊ NÃO É MAGNATA");
                tentativas++;
            }
            else
            {
                MessageBox.Show("SENHA INCORRETA");
                tentativas++;
            }
        }
    }
}
