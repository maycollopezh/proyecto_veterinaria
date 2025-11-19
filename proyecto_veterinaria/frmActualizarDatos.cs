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
    public partial class frmActualizarDatos : Form
    {
        public frmActualizarDatos()
        {
            InitializeComponent();
        }





        private void ShowMessage()
        {
            MessageBox.Show("Módulo de modificación en construcción (Requiere Base de Datos).");
        }

        private void frmActualizarDatos_Load(object sender, EventArgs e)
        {

        }


        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModPropietario_Click_1(object sender, EventArgs e) => ShowMessage();

        private void btnModMascota_Click(object sender, EventArgs e) => ShowMessage();

        private void btnModConsulta_Click(object sender, EventArgs e) => ShowMessage();

        private void btnModVacunas_Click(object sender, EventArgs e) => ShowMessage();

        private void btnModReceta_Click(object sender, EventArgs e) => ShowMessage();

        private void btnModPeluqueria_Click(object sender, EventArgs e) => ShowMessage();

        private void btnModMedico_Click(object sender, EventArgs e) => ShowMessage();


        // Como no tenemos diseños específicos para las pantallas de "Modificar",
        // por ahora mostraremos un mensaje. Más adelante, podrías reutlizar 
        // los formularios de "Nuevo" cargando los datos existentes.
    }
}
