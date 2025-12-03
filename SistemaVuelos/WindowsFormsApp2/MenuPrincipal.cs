using System;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

    

        // Clientes
        private void button1_Click(object sender, EventArgs e)
        {
            ClientesForm clientes = new ClientesForm();
            clientes.ShowDialog();
        }

        // Aerolineas
        private void button2_Click(object sender, EventArgs e)
        {
            AerolineasForm aerolineas = new AerolineasForm();
            aerolineas.ShowDialog();

        }

        // Paises
        private void button3_Click(object sender, EventArgs e)
        {
            PaisesForm paises = new PaisesForm();
            paises.ShowDialog();
        }

        // Integrantes
        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Integrantes del Grupo:\n- Jara Robleto\n- Melvin Navarro\n- Richard Rojas", "Acerca de");
        }

        // Salir
        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       

        // Vuelos 
        private void button6_Click(object sender, EventArgs e)
        {
         
            VuelosForm vuelos = new VuelosForm("General");

            
            vuelos.ShowDialog();
        }

        // Configuración
        private void button7_Click(object sender, EventArgs e)
        {
           
            MessageBox.Show("Configuración del Sistema", "Configuración");
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}