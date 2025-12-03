using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class PaisesForm : Form
    {
        private List<Pais> listaPaises;
        private string clienteVieneDe;

        public PaisesForm(string cliente = "")
        {
            InitializeComponent();
            clienteVieneDe = cliente;

            if (cliente != "") lblTitulo.Text = "DESTINO PARA: " + cliente.ToUpper();

            listaPaises = new List<Pais>();
            Cargar20Paises();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaPaises;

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
                Pais paisSeleccionado = (Pais)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                this.Hide();

                AerolineasForm formAero = new AerolineasForm(clienteVieneDe, paisSeleccionado.Nombre);

                if (formAero.ShowDialog() == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    this.Show();
                }
            }
        }

        private void Cargar20Paises()
        {
            listaPaises.Add(new Pais("Argentina", "AR", "América del Sur"));
            listaPaises.Add(new Pais("Australia", "AU", "Oceanía"));
            listaPaises.Add(new Pais("Brasil", "BR", "América del Sur"));
            listaPaises.Add(new Pais("Canadá", "CA", "América del Norte"));
            listaPaises.Add(new Pais("Chile", "CL", "América del Sur"));
            listaPaises.Add(new Pais("China", "CN", "Asia"));
            listaPaises.Add(new Pais("Colombia", "CO", "América del Sur"));
            listaPaises.Add(new Pais("Costa Rica", "CR", "América Central"));
            listaPaises.Add(new Pais("Cuba", "CU", "América Central"));
            listaPaises.Add(new Pais("España", "ES", "Europa"));
            listaPaises.Add(new Pais("Estados Unidos", "US", "América del Norte"));
            listaPaises.Add(new Pais("Francia", "FR", "Europa"));
            listaPaises.Add(new Pais("Alemania", "DE", "Europa"));
            listaPaises.Add(new Pais("Italia", "IT", "Europa"));
            listaPaises.Add(new Pais("Japón", "JP", "Asia"));
            listaPaises.Add(new Pais("México", "MX", "América del Norte"));
            listaPaises.Add(new Pais("Panamá", "PA", "América Central"));
            listaPaises.Add(new Pais("Perú", "PE", "América del Sur"));
            listaPaises.Add(new Pais("Reino Unido", "GB", "Europa"));
            listaPaises.Add(new Pais("Rusia", "RU", "Europa/Asia"));
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PaisesForm_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }

        public class Pais
        {
            public string Nombre { get; set; }
            public string Codigo { get; set; }
            public string Continente { get; set; }

            public Pais(string n, string c, string co)
            {
                Nombre = n; Codigo = c; Continente = co;
            }
        }
    }
}