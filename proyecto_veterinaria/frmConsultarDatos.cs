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
    public partial class frmConsultarDatos : Form
    {
        public frmConsultarDatos()
        {
            InitializeComponent();
        }


        private void btnGeneral_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Para ver este reporte necesitamos conectar la Base de Datos.");
        }

        // Vincula los eventos Click de los otros botones a btnGeneral_Click en el diseñador
        // o crea métodos individuales si prefieres.

        private void frmConsultarDatos_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVerConsulta_Click(object sender, EventArgs e)
        {
            frmVerConsultas ver = new frmVerConsultas();
            ver.ShowDialog();
        }

        private void btnConPropietario_Click(object sender, EventArgs e) => btnGeneral_Click(sender, e);

        private void btnConMascota_Click(object sender, EventArgs e) => btnGeneral_Click(sender, e);

        private void btnVerVacunas_Click(object sender, EventArgs e) => btnGeneral_Click(sender, e);

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
