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
    public partial class frmRecetaMedica : Form
    {
        public frmRecetaMedica()
        {
            InitializeComponent();
        }

        private void frmRecetaMedica_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdReceta.Clear();
            rtbDetalle.Clear();
            txtCantReceta.Clear();
        }

        private void btnBuscarMascota_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN
            txtNombreMascota.Text = "Luna";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbDetalle.Text))
            {
                MessageBox.Show("Escriba el detalle de la receta.");
                return;
            }
            // INSERT INTO RECETAS
            MessageBox.Show("Receta guardada e impresa (simulado).");
            this.Close(); // Generalmente al guardar la receta se cierra
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
