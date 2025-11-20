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
    public partial class frmNuevaConsulta : Form
    {
        public frmNuevaConsulta()
        {
            InitializeComponent();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void frmNuevaConsulta_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscarMascota_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN DE BÚSQUEDA DE PACIENTE
            if (!string.IsNullOrEmpty(txtIdMascota.Text))
            {
                txtNombreMascota.Text = "Firulais";
                txtPropNombre.Text = "Maria";
                txtPropApellido.Text = "Gomez";
                txtTipo.Text = "Perro";
                txtSexo.Text = "Macho";
                txtRaza.Text = "Labrador";

                // Simulamos traer el expediente
                txtCodExpediente.Text = "EXP-" + txtIdMascota.Text;
            }
            else
            {
                MessageBox.Show("Ingrese ID Mascota");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbDiagnostico.Text))
            {
                MessageBox.Show("Debe ingresar un diagnóstico.", "Falta Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AQUÍ INSERT INTO CONSULTAS
            MessageBox.Show("Consulta guardada correctamente.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkReceta_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Abre el formulario de receta pasando datos (si fuera avanzado)
            // Por ahora solo lo abrimos
            frmRecetaMedica receta = new frmRecetaMedica();
            receta.ShowDialog();
        }

        private void btnActualizarExp_Click(object sender, EventArgs e)
        {
            // Lógica para actualizar estado del historial clínico
            MessageBox.Show("Expediente actualizado.");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
