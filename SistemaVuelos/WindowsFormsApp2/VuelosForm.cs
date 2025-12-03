using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class VuelosForm : Form
    {
        // --- EL TRUCO DE MAGIA: "static" ---
        // Al ser static, esta lista vive en la memoria RAM y NO se borra al cerrar la ventana.
        private static List<Vuelo> listaVuelos = new List<Vuelo>();

        // El asistente para la tabla
        private BindingSource bindingSource;

        public VuelosForm(string titulo = "General")
        {
            InitializeComponent();

            if (lblTitulo != null && titulo != "General")
                lblTitulo.Text = "VUELOS: " + titulo.ToUpper();

            // Configuramos el asistente
            bindingSource = new BindingSource();

            // Le decimos que use la lista estática (la que no se borra)
            bindingSource.DataSource = listaVuelos;

            if (dataGridView1 != null)
            {
                dataGridView1.DataSource = bindingSource;
            }
        }

        // Función para recibir nuevos vuelos desde AerolineasForm
        public void RecibirVueloTemporal(string num, string cliente, string destino, string aerolinea, string fecha)
        {
            Vuelo nuevo = new Vuelo
            {
                NoVuelo = num,
                Cliente = cliente,
                Destino = destino,
                Aerolinea = aerolinea,
                FechaHora = fecha
            };

            listaVuelos.Add(nuevo);

            // Refrescamos la tabla para que se vea el cambio
            bindingSource.ResetBindings(false);
        }

        // --- BOTÓN 1: VOLVER (Salir al menú) ---
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Al cerrar, la lista "static" SE MANTIENE VIVA en memoria
        }

        // --- BOTÓN 2: AGREGAR ---
        private void button2_Click(object sender, EventArgs e)
        {
            FormNuevoVuelo form = new FormNuevoVuelo();
            if (form.ShowDialog() == DialogResult.OK)
            {
                RecibirVueloTemporal(form.NumVuelo, form.Cliente, form.Pais, form.Aerolinea, form.FechaHora);
            }
        }

        // --- BOTÓN 3: EDITAR ---
        private void button3_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null)
            {
                MessageBox.Show("Selecciona un vuelo para editar.");
                return;
            }

            Vuelo seleccionado = (Vuelo)bindingSource.Current;
            FormNuevoVuelo form = new FormNuevoVuelo();
            form.PrellenarDatos(seleccionado.Cliente, seleccionado.Destino, seleccionado.Aerolinea);

            if (form.ShowDialog() == DialogResult.OK)
            {
                seleccionado.NoVuelo = form.NumVuelo;
                seleccionado.Cliente = form.Cliente;
                seleccionado.Destino = form.Pais;
                seleccionado.Aerolinea = form.Aerolinea;
                seleccionado.FechaHora = form.FechaHora;
                bindingSource.ResetBindings(false);
            }
        }

        // --- BOTÓN 4: BORRAR ---
        private void button4_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            if (MessageBox.Show("¿Eliminar vuelo?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();
            }
        }

        private void VuelosForm_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // CLASE VUELO
        public class Vuelo
        {
            public string NoVuelo { get; set; }
            public string Cliente { get; set; }
            public string Aerolinea { get; set; }
            public string Destino { get; set; }
            public string FechaHora { get; set; }
        }
    }
}