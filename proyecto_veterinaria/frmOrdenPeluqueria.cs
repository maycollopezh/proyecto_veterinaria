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
    public partial class frmOrdenPeluqueria : Form
    {
        public frmOrdenPeluqueria()
        {
            InitializeComponent();
            cmbTipoServicio.Items.AddRange(new string[] { "Baño", "Corte de Pelo", "Corte de Uñas", "Completo" });

            // Configurar DateTimePickers para mostrar solo Hora
            dtpHoraEntrada.Format = DateTimePickerFormat.Time;
            dtpHoraEntrada.ShowUpDown = true;
            dtpHoraSalida.Format = DateTimePickerFormat.Time;
            dtpHoraSalida.ShowUpDown = true;
        }



        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscarMascota_Click(object sender, EventArgs e)
        {
            // SIMULACIÓN
            txtNombreMascota.Text = "Rex";
            txtPropNombre.Text = "Ana Lopez";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // INSERT INTO PELUQUERIA
            MessageBox.Show("Orden de peluquería generada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtCantServicios_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
