using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_veterinaria
{
    public partial class frmVerConsultas : Form
    {
        public frmVerConsultas()
        {
            InitializeComponent();
            ConfigurarGrid();
        }

        private void frmVerConsultas_Load(object sender, EventArgs e)
        {

        }

        private void ConfigurarGrid()
        {
            // Configuramos las columnas manualmente para simular la BD
            dgvConsultas.Columns.Add("ID", "Cód Consulta");
            dgvConsultas.Columns.Add("Mascota", "Mascota");
            dgvConsultas.Columns.Add("Medico", "Médico");
            dgvConsultas.Columns.Add("Fecha", "Fecha");
            dgvConsultas.Columns.Add("Diagnostico", "Diagnóstico");

            // Ajuste visual básico
            dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvConsultas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVerTodo_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN: Llenar la tabla con datos falsos para probar
            dgvConsultas.Rows.Clear();
            dgvConsultas.Rows.Add("001", "Firulais", "Dr. House", "18/11/2023", "Dolor estomacal");
            dgvConsultas.Rows.Add("002", "Michi", "Dra. Grey", "19/11/2023", "Vacuna anual");
            dgvConsultas.Rows.Add("003", "Piolín", "Dr. House", "20/11/2023", "Ala rota");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Simulación de filtro
            string busqueda = txtBuscarCodigo.Text;
            if (busqueda == "001")
            {
                dgvConsultas.Rows.Clear();
                dgvConsultas.Rows.Add("001", "Firulais", "Dr. House", "18/11/2023", "Dolor estomacal");
            }
            else
            {
                MessageBox.Show("No se encontró la consulta (Prueba con 001).");
            }
        }
    }
}
