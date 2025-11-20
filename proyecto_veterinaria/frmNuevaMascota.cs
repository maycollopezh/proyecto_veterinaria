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
    public partial class frmNuevaMascota : Form
    {
        public frmNuevaMascota()
        {
            InitializeComponent();
            // Llenar combos con datos de prueba
            cmbTipo.Items.AddRange(new string[] { "Perro", "Gato", "Ave", "Roedor", "Otro" });
            cmbSexo.Items.AddRange(new string[] { "Macho", "Hembra" });
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtBuscarPropietario.Clear();
            txtPropNombre.Clear();
            txtPropApellido.Clear();
            txtNombreMascota.Clear();
            txtRaza.Clear();
            txtPeso.Clear();
            cmbTipo.SelectedIndex = -1;
            cmbSexo.SelectedIndex = -1;
            dtpFechaNacimiento.Value = DateTime.Now;
        }

        private void btnBuscarPropietario_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN DE BÚSQUEDA
            // Aquí haremos una consulta SELECT a la BD buscando por DNI o Nombre
            if (txtBuscarPropietario.Text != "")
            {
                txtPropNombre.Text = "Juan"; // Dato simulado
                txtPropApellido.Text = "Perez"; // Dato simulado
            }
            else
            {
                MessageBox.Show("Ingrese un dato para buscar al dueño.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreMascota.Text) || string.IsNullOrWhiteSpace(txtPropNombre.Text))
            {
                MessageBox.Show("Debe asignar un propietario y un nombre a la mascota.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AQUÍ CÓDIGO INSERT PARA GUARDAR MASCOTA

            MessageBox.Show("Mascota registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnLimpiar_Click_1(sender, e);
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void frmNuevaMascota_Load(object sender, EventArgs e)
        {

        }
    }
}
