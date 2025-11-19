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
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            frmNuevoCliente cliente = new frmNuevoCliente();
            cliente.ShowDialog();
        }

        private void btnNuevaMascota_Click(object sender, EventArgs e)
        {
            frmNuevaMascota mascota = new frmNuevaMascota();
            mascota.ShowDialog();
        }

        private void btnNuevoMedico_Click(object sender, EventArgs e)
        {
            frmNuevoMedico medico = new frmNuevoMedico();
            medico.ShowDialog();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            frmActualizarDatos actualizar = new frmActualizarDatos();
            actualizar.ShowDialog();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            frmConsultarDatos consultar = new frmConsultarDatos();
            consultar.ShowDialog();
        }

        private void btnAccesoVacunas_Click(object sender, EventArgs e)
        {
            frmNuevaVacuna vacuna = new frmNuevaVacuna();
            vacuna.ShowDialog();
        }

        private void btnAccesoPeluqueria_Click(object sender, EventArgs e)
        {
            frmOrdenPeluqueria peluqueria = new frmOrdenPeluqueria();
            peluqueria.ShowDialog();
        }

        private void btnAccesoConsulta_Click(object sender, EventArgs e)
        {
            frmNuevaConsulta consulta = new frmNuevaConsulta();
            consulta.ShowDialog();
        }

        private void btnAccesoHistorial_Click(object sender, EventArgs e)
        {
            frmHistorial historial = new frmHistorial();
            historial.ShowDialog();
        }
    }
}
