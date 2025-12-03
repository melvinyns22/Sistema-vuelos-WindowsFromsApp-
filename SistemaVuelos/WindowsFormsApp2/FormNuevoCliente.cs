using System;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class FormNuevoCliente : Form
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Tipo { get; set; }

        public FormNuevoCliente()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Para valida que el código sea solo número
            int codigoNum;
            if (int.TryParse(txtCodigo.Text, out codigoNum))
            {
                Codigo = codigoNum;
                Nombre = txtNombre.Text;
                Direccion = txtDireccion.Text;
                Telefono = txtTelefono.Text;
                Correo = txtCorreo.Text;
                Tipo = txtTipo.Text;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("El Código debe ser un número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RellenarDatos(int codigo, string nombre, string dir, string tel, string mail, string tipo)
        {
            txtCodigo.Text = codigo.ToString();
            txtNombre.Text = nombre;
            txtDireccion.Text = dir;
            txtTelefono.Text = tel;
            txtCorreo.Text = mail;
            txtTipo.Text = tipo;
        }

        private void FormNuevoCliente_Load(object sender, EventArgs e)
        {

        }
    }
}