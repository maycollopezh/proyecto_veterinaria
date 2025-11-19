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
    public partial class frmNuevoMedico : Form
    {
        public frmNuevoMedico()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdMedico.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtDireccion.Clear();
            txtMunicipio.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            cmbDepartamento.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdMedico.Text) || string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("El ID y el Nombre son obligatorios.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AQUÍ CÓDIGO INSERT PARA LA TABLA MEDICOS
            MessageBox.Show("Médico registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnLimpiar_Click(sender, e);
        }
    }
}
