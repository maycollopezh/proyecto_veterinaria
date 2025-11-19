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
    public partial class frmNuevoCliente : Form
    {
        public frmNuevoCliente()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtDireccion.Clear();
            txtMunicipio.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            cmbDepartamento.SelectedIndex = -1;
            txtNombres.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(txtNombres.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor complete los campos obligatorios (Nombre, Teléfono).", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AQUÍ IRÁ EL CÓDIGO INSERT INTO BASE DE DATOS

            MessageBox.Show("Cliente registrado con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnLimpiar_Click(sender, e); // Limpiamos después de guardar
        }

        private void lnkAgregarMascota_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Acceso directo para ir a registrar mascota inmediatamente
            frmNuevaMascota mascota = new frmNuevaMascota();
            mascota.ShowDialog();
        }
    }
}
