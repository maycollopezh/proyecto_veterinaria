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
    public partial class frmHistorial : Form
    {
        public frmHistorial()
        {
            InitializeComponent();
        }

        private void frmHistorial_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHistorialConsultas_Click(object sender, EventArgs e)
        {
            // Reutilizamos la pantalla de Ver Consultas
            frmVerConsultas ver = new frmVerConsultas();
            ver.ShowDialog();
        }

        private void btnHistorialVacunas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mostrar historial de vacunas...");
        }
        // Igual para los otros...
    }
}
