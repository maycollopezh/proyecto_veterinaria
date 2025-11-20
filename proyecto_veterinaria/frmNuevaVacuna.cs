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
    public partial class frmNuevaVacuna : Form
    {
        public frmNuevaVacuna()
        {
            InitializeComponent();
            cmbNombreVacuna.Items.AddRange(new string[] { "Rabia", "Parvovirus", "Moquillo", "Séxtuple" });
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscarMascota_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN DATOS MASCOTA
            txtNombreMascota.Text = "Michi";
            txtPropNombre.Text = "Carlos";
            txtRaza.Text = "Siames";
            txtCodExpediente.Text = "EXP-999";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbNombreVacuna.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una vacuna.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // INSERT INTO VACUNAS
            MessageBox.Show("Vacuna registrada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
