namespace MecanicaSistema_YE
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            //verificação se os campos combinam para autenticação
            if (textLogin.Text == "Jailson" & textLoggin.Text == "Mendes")
            {
                //instanciar a outra tela a ser aberta
                telaInicial menu = new telaInicial();

                //ocultar a tela de login
                this.Hide();

                //abrir a tela inicial, o menu
                menu.ShowDialog();


            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
