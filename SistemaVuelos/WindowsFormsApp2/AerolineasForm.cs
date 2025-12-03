using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class AerolineasForm : Form
    {
        private List<Aerolinea> listaAerolineas;

        private string clienteGuardado;
        private string paisGuardado;

        public AerolineasForm(string cliente = "", string pais = "")
        {
            InitializeComponent();

            clienteGuardado = cliente;
            paisGuardado = pais;

            if (pais != "")
                label1.Text = "AEROLÍNEAS EN: " + pais.ToUpper();

            listaAerolineas = new List<Aerolinea>();
            CargarAerolineasFijas();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaAerolineas;

            // Esto sirve para limpiar y asignar el evento para evitar duplicados
            this.dataGridView1.CellDoubleClick -= new DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellDoubleClick += new DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Validación de seguridad: Evita que el programa falle si el usuario hace clic en los
            // encabezados (índice -1) en lugar de una fila de datos real.
            if (e.RowIndex == -1) return;

            
            if (e.RowIndex >= 0)
            {
                Aerolinea aero = (Aerolinea)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                FormNuevoVuelo formRegistro = new FormNuevoVuelo();
                formRegistro.PrellenarDatos(clienteGuardado, paisGuardado, aero.NombreAerolinea);

                this.Hide();

                if (formRegistro.ShowDialog() == DialogResult.OK)
                {
                    string nombreTitulo = aero.NombreAerolinea ?? "General";
                    VuelosForm formVuelos = new VuelosForm(nombreTitulo);

                    formVuelos.RecibirVueloTemporal(
                        formRegistro.NumVuelo,
                        formRegistro.Cliente,
                        formRegistro.Pais,
                        formRegistro.Aerolinea,
                        formRegistro.FechaHora
                    );

                    formVuelos.ShowDialog();

                    this.DialogResult = DialogResult.OK;
                }

                this.Close();
            }
        }

        private void CargarAerolineasFijas()
        {
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 1, NombreAerolinea = "American Airlines", Direccion = "Texas", Telefono = "123", Correo = "aa@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 2, NombreAerolinea = "Delta Air Lines", Direccion = "Atlanta", Telefono = "123", Correo = "dl@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 3, NombreAerolinea = "Avianca", Direccion = "Bogotá", Telefono = "123", Correo = "av@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 4, NombreAerolinea = "Iberia", Direccion = "Madrid", Telefono = "123", Correo = "ib@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 5, NombreAerolinea = "Air France", Direccion = "París", Telefono = "123", Correo = "af@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 6, NombreAerolinea = "Lufthansa", Direccion = "Frankfurt", Telefono = "123", Correo = "lh@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 7, NombreAerolinea = "Copa Airlines", Direccion = "Panamá", Telefono = "123", Correo = "cm@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 8, NombreAerolinea = "Aeroméxico", Direccion = "CDMX", Telefono = "123", Correo = "am@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 9, NombreAerolinea = "British Airways", Direccion = "Londres", Telefono = "123", Correo = "ba@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 10, NombreAerolinea = "Qatar Airways", Direccion = "Doha", Telefono = "123", Correo = "qa@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 11, NombreAerolinea = "Emirates", Direccion = "Dubái", Telefono = "123", Correo = "ek@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 12, NombreAerolinea = "KLM Royal Dutch", Direccion = "Ámsterdam", Telefono = "123", Correo = "kl@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 13, NombreAerolinea = "United Airlines", Direccion = "Chicago", Telefono = "123", Correo = "ua@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 14, NombreAerolinea = "Turkish Airlines", Direccion = "Estambul", Telefono = "123", Correo = "tk@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 15, NombreAerolinea = "LATAM Airlines", Direccion = "Santiago", Telefono = "123", Correo = "la@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 16, NombreAerolinea = "Air Canada", Direccion = "Montreal", Telefono = "123", Correo = "ac@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 17, NombreAerolinea = "Qantas", Direccion = "Sídney", Telefono = "123", Correo = "qf@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 18, NombreAerolinea = "Singapore Airlines", Direccion = "Singapur", Telefono = "123", Correo = "sq@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 19, NombreAerolinea = "ANA All Nippon", Direccion = "Tokio", Telefono = "123", Correo = "nh@email.com" });
            listaAerolineas.Add(new Aerolinea { CodigoAerolinea = 20, NombreAerolinea = "Swiss Intl Lines", Direccion = "Zúrich", Telefono = "123", Correo = "lx@email.com" });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AerolineasForm_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void AerolineasForm_Load_1(object sender, EventArgs e) { }

        public class Aerolinea
        {
            public int CodigoAerolinea { get; set; }
            public string NombreAerolinea { get; set; }
            public string Direccion { get; set; }
            public string Telefono { get; set; }
            public string Correo { get; set; }
        }
    }
}