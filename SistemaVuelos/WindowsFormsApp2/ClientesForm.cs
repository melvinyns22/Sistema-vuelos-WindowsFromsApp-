using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaVuelos
{
    public partial class ClientesForm : Form
    {
        
        private List<Cliente> clientes = new List<Cliente>();

        public ClientesForm()
        {
            InitializeComponent();

          
            CargarClientesDelExcel();

          
            ActualizarTabla();

            // evento de doble clic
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
                    Cliente seleccionado = (Cliente)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                    this.Hide();

                    PaisesForm formPaises = new PaisesForm(seleccionado.NombreCliente);

                    if (formPaises.ShowDialog() == DialogResult.OK)
                    {
                        this.Close(); 
                    }
                    else
                    {
                        this.Show(); 
                    }
                }
            }

        private void CargarClientesDelExcel()
        {
            clientes.Add(new Cliente { CodigoCliente = 1, NombreCliente = "Juan Pérez", Direccion = "Calle 1 Norte", Telefono = "8811-0001", Correo = "juan.perez@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 2, NombreCliente = "María González", Direccion = "Av. Central 12", Telefono = "8811-0002", Correo = "maria.gonzalez@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 3, NombreCliente = "Carlos Rodríguez", Direccion = "Barrio Sur 45", Telefono = "8811-0003", Correo = "carlos.rod@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 4, NombreCliente = "Ana López", Direccion = "Plaza Mayor 8", Telefono = "8811-0004", Correo = "ana.lopez@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 5, NombreCliente = "Luis Martínez", Direccion = "Calle Real 99", Telefono = "8811-0005", Correo = "luis.mar@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 6, NombreCliente = "Laura Sánchez", Direccion = "Residencial Los Pinos", Telefono = "8811-0006", Correo = "laura.san@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 7, NombreCliente = "Pedro Gómez", Direccion = "Villa Nueva 3", Telefono = "8811-0007", Correo = "pedro.gomez@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 8, NombreCliente = "Sofía Díaz", Direccion = "Calle La Paz 22", Telefono = "8811-0008", Correo = "sofia.diaz@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 9, NombreCliente = "Miguel Hernández", Direccion = "Av. Libertad 7", Telefono = "8811-0009", Correo = "miguel.h@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 10, NombreCliente = "Elena Torres", Direccion = "Paseo del Sol 5", Telefono = "8811-0010", Correo = "elena.torres@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 11, NombreCliente = "Javier Ruiz", Direccion = "Calle El Bosque", Telefono = "8811-0011", Correo = "javier.ruiz@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 12, NombreCliente = "Lucía Flores", Direccion = "Av. Las Flores 10", Telefono = "8811-0012", Correo = "lucia.flores@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 13, NombreCliente = "David Álvarez", Direccion = "Calle 5 Este", Telefono = "8811-0013", Correo = "david.alv@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 14, NombreCliente = "Paula Romero", Direccion = "Barrio San Juan", Telefono = "8811-0014", Correo = "paula.rom@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 15, NombreCliente = "Jorge Castillo", Direccion = "Urb. Santa Ana", Telefono = "8811-0015", Correo = "jorge.cas@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 16, NombreCliente = "Carmen Acuña", Direccion = "Calle Principal", Telefono = "8811-0016", Correo = "carmen.acu@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 17, NombreCliente = "Raúl Benítez", Direccion = "Av. del Rio", Telefono = "8811-0017", Correo = "raul.ben@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 18, NombreCliente = "Rosa Morales", Direccion = "Calle 10 Sur", Telefono = "8811-0018", Correo = "rosa.mor@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 19, NombreCliente = "Andrés Ortega", Direccion = "Barrio El Carmen", Telefono = "8811-0019", Correo = "andres.ort@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 20, NombreCliente = "Isabel Ramos", Direccion = "Plaza España", Telefono = "8811-0020", Correo = "isabel.ram@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 21, NombreCliente = "Fernando Delgado", Direccion = "Calle 8 Oeste", Telefono = "8811-0021", Correo = "fernando.del@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 22, NombreCliente = "Patricia Castro", Direccion = "Av. Bolivar", Telefono = "8811-0022", Correo = "patricia.cas@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 23, NombreCliente = "Alberto Ortiz", Direccion = "Residencial Altamira", Telefono = "8811-0023", Correo = "alberto.ort@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 24, NombreCliente = "Silvia Rubio", Direccion = "Calle Las Palmas", Telefono = "8811-0024", Correo = "silvia.rub@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 25, NombreCliente = "Ricardo Marín", Direccion = "Barrio San Pedro", Telefono = "8811-0025", Correo = "ricardo.mar@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 26, NombreCliente = "Teresa Suárez", Direccion = "Av. Universitaria", Telefono = "8811-0026", Correo = "teresa.sua@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 27, NombreCliente = "Manuel Gil", Direccion = "Calle El Recreo", Telefono = "8811-0027", Correo = "manuel.gil@email.com", Tipo = "Frecuente" });
            clientes.Add(new Cliente { CodigoCliente = 28, NombreCliente = "Beatriz Navarro", Direccion = "Urb. Los Robles", Telefono = "8811-0028", Correo = "beatriz.nav@email.com", Tipo = "VIP" });
            clientes.Add(new Cliente { CodigoCliente = 29, NombreCliente = "Gabriel Serrano", Direccion = "Paseo Xolotlan", Telefono = "8811-0029", Correo = "gabriel.ser@email.com", Tipo = "Ocasional" });
            clientes.Add(new Cliente { CodigoCliente = 30, NombreCliente = "Adriana Molina", Direccion = "Calle La Cruz", Telefono = "8811-0030", Correo = "adriana.mol@email.com", Tipo = "Frecuente" });
        }

        private void ActualizarTabla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = clientes;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormNuevoCliente formulario = new FormNuevoCliente();
            if (formulario.ShowDialog() == DialogResult.OK)
            {
                Cliente nuevo = new Cliente();
                nuevo.CodigoCliente = formulario.Codigo;
                nuevo.NombreCliente = formulario.Nombre;
                nuevo.Direccion = formulario.Direccion;
                nuevo.Telefono = formulario.Telefono;
                nuevo.Correo = formulario.Correo;
                nuevo.Tipo = formulario.Tipo;

                clientes.Add(nuevo);
                ActualizarTabla();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Cliente seleccionado = (Cliente)dataGridView1.CurrentRow.DataBoundItem;
                FormNuevoCliente formulario = new FormNuevoCliente();

                formulario.RellenarDatos(
                    seleccionado.CodigoCliente,
                    seleccionado.NombreCliente,
                    seleccionado.Direccion,
                    seleccionado.Telefono,
                    seleccionado.Correo,
                    seleccionado.Tipo
                );

                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    seleccionado.CodigoCliente = formulario.Codigo;
                    seleccionado.NombreCliente = formulario.Nombre;
                    seleccionado.Direccion = formulario.Direccion;
                    seleccionado.Telefono = formulario.Telefono;
                    seleccionado.Correo = formulario.Correo;
                    seleccionado.Tipo = formulario.Tipo;
                    ActualizarTabla();
                }
            }
            else
            {
                MessageBox.Show("Selecciona una fila para editar.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (MessageBox.Show("¿Borrar cliente?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Cliente seleccionado = (Cliente)dataGridView1.CurrentRow.DataBoundItem;
                    clientes.Remove(seleccionado);
                    ActualizarTabla();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClientesForm_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        public class Cliente
        {
            public int CodigoCliente { get; set; }
            public string NombreCliente { get; set; }
            public string Direccion { get; set; }
            public string Telefono { get; set; }
            public string Correo { get; set; }
            public string Tipo { get; set; }
        }
    }
}