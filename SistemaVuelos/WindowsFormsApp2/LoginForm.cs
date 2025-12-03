using System;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // Botón INGRESAR
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string password = txtPassword.Text;

            // Validación
            if (usuario == "admin" && password == "123")
            {
                MessageBox.Show("Bienvenido al Sistema");

                this.Hide();

                MenuPrincipal menu = new MenuPrincipal();
                menu.Show();
            }
            else
            {
                MessageBox.Show("Datos incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // Botón CERRAR
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}