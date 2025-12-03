using System;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class FormNuevoVuelo : Form
    {
        public string NumVuelo { get; set; }
        public string Cliente { get; set; }
        public string Pais { get; set; }
        public string Aerolinea { get; set; }
        public string FechaHora { get; set; }

        public FormNuevoVuelo()
        {
            InitializeComponent();

            CargarListasCompletas();
        }

        public void PrellenarDatos(string cliente, string pais, string aerolinea)
        {
            // Validación: Verifica que el texto no sea nulo ni vacío antes de asignarlo al ComboBox.
            if (!string.IsNullOrEmpty(cliente))
                comboBox1.Text = cliente;

            if (!string.IsNullOrEmpty(pais))
                comboBox2.Text = pais;

            if (!string.IsNullOrEmpty(aerolinea))
                comboBox3.Text = aerolinea;
        }

        private void CargarListasCompletas()
        { 
            // 30 CLIENTES DEL EXCEL
            comboBox1.Items.AddRange(new string[] {
                "Juan Pérez", "María González", "Carlos Rodríguez", "Ana López", "Luis Martínez",
                "Laura Sánchez", "Pedro Gómez", "Sofía Díaz", "Miguel Hernández", "Elena Torres",
                "Javier Ruiz", "Lucía Flores", "David Álvarez", "Paula Romero", "Jorge Castillo",
                "Carmen Acuña", "Raúl Benítez", "Rosa Morales", "Andrés Ortega", "Isabel Ramos",
                "Fernando Delgado", "Patricia Castro", "Alberto Ortiz", "Silvia Rubio", "Ricardo Marín",
                "Teresa Suárez", "Manuel Gil", "Beatriz Navarro", "Gabriel Serrano", "Adriana Molina"
            });
            comboBox1.SelectedIndex = -1; 

            // 20 PAÍSES
            comboBox2.Items.AddRange(new string[] {
                "Argentina", "Australia", "Brasil", "Canadá", "Chile",
                "China", "Colombia", "Costa Rica", "Cuba", "España",
                "Estados Unidos", "Francia", "Alemania", "Italia", "Japón",
                "México", "Panamá", "Perú", "Reino Unido", "Rusia"
            });
            comboBox2.SelectedIndex = -1;

            // 20 AEROLÍNEAS
            comboBox3.Items.AddRange(new string[] {
                "American Airlines", "Delta Air Lines", "Avianca", "Iberia", "Air France",
                "Lufthansa", "Copa Airlines", "Aeroméxico", "British Airways", "Qatar Airways",
                "Emirates", "KLM Royal Dutch", "United Airlines", "Turkish Airlines", "LATAM Airlines",
                "Air Canada", "Qantas", "Singapore Airlines", "ANA All Nippon", "Swiss Intl Lines"
            });
            comboBox3.SelectedIndex = -1;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Revisa : Si el índice es -1, significa que no seleccionó nada.
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona un Cliente.");
                return;
            }

            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona un País de Destino.");
                return;
            }

            if (comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona una Aerolínea.");
                return;
            }

            // "IsNullOrWhiteSpace" verifica si está vacío o solo tiene espacios en blanco.
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor escribe el Número de Vuelo.");
                return; 
            }


            NumVuelo = textBox1.Text;        
            Cliente = comboBox1.Text;        
            Pais = comboBox2.Text;           
            Aerolinea = comboBox3.Text;      

            FechaHora = dateTimePicker1.Value.ToString("dd/MM/yyyy HH:mm");

            this.DialogResult = DialogResult.OK;

            this.Close();
        }

        // BOTÓN CANCELAR
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}