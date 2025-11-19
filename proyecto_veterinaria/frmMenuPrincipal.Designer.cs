namespace proyecto_veterinaria
{
    partial class frmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNuevoCliente = new Button();
            btnNuevaMascota = new Button();
            btnNuevoMedico = new Button();
            btnActualizar = new Button();
            btnConsultar = new Button();
            btnCerrar = new Button();
            btnAccesoVacunas = new Button();
            btnAccesoPeluqueria = new Button();
            btnAccesoConsulta = new Button();
            btnAccesoHistorial = new Button();
            SuspendLayout();
            // 
            // btnNuevoCliente
            // 
            btnNuevoCliente.Location = new Point(16, 36);
            btnNuevoCliente.Name = "btnNuevoCliente";
            btnNuevoCliente.Size = new Size(112, 23);
            btnNuevoCliente.TabIndex = 0;
            btnNuevoCliente.Text = "Nuevo Cliente";
            btnNuevoCliente.UseVisualStyleBackColor = true;
            btnNuevoCliente.Click += btnNuevoCliente_Click;
            // 
            // btnNuevaMascota
            // 
            btnNuevaMascota.Location = new Point(16, 109);
            btnNuevaMascota.Name = "btnNuevaMascota";
            btnNuevaMascota.Size = new Size(112, 23);
            btnNuevaMascota.TabIndex = 1;
            btnNuevaMascota.Text = "Nueva Mascota";
            btnNuevaMascota.UseVisualStyleBackColor = true;
            btnNuevaMascota.Click += btnNuevaMascota_Click;
            // 
            // btnNuevoMedico
            // 
            btnNuevoMedico.Location = new Point(16, 167);
            btnNuevoMedico.Name = "btnNuevoMedico";
            btnNuevoMedico.Size = new Size(112, 23);
            btnNuevoMedico.TabIndex = 2;
            btnNuevoMedico.Text = "Nuevo Médico";
            btnNuevoMedico.UseVisualStyleBackColor = true;
            btnNuevoMedico.Click += btnNuevoMedico_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(16, 231);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(16, 282);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(16, 346);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnAccesoVacunas
            // 
            btnAccesoVacunas.Location = new Point(264, 36);
            btnAccesoVacunas.Name = "btnAccesoVacunas";
            btnAccesoVacunas.Size = new Size(75, 23);
            btnAccesoVacunas.TabIndex = 6;
            btnAccesoVacunas.Text = "Vacunas";
            btnAccesoVacunas.UseVisualStyleBackColor = true;
            btnAccesoVacunas.Click += btnAccesoVacunas_Click;
            // 
            // btnAccesoPeluqueria
            // 
            btnAccesoPeluqueria.Location = new Point(372, 36);
            btnAccesoPeluqueria.Name = "btnAccesoPeluqueria";
            btnAccesoPeluqueria.Size = new Size(75, 23);
            btnAccesoPeluqueria.TabIndex = 7;
            btnAccesoPeluqueria.Text = "Peluquería";
            btnAccesoPeluqueria.UseVisualStyleBackColor = true;
            btnAccesoPeluqueria.Click += btnAccesoPeluqueria_Click;
            // 
            // btnAccesoConsulta
            // 
            btnAccesoConsulta.Location = new Point(484, 36);
            btnAccesoConsulta.Name = "btnAccesoConsulta";
            btnAccesoConsulta.Size = new Size(75, 23);
            btnAccesoConsulta.TabIndex = 8;
            btnAccesoConsulta.Text = "Consulta";
            btnAccesoConsulta.UseVisualStyleBackColor = true;
            btnAccesoConsulta.Click += btnAccesoConsulta_Click;
            // 
            // btnAccesoHistorial
            // 
            btnAccesoHistorial.Location = new Point(602, 36);
            btnAccesoHistorial.Name = "btnAccesoHistorial";
            btnAccesoHistorial.Size = new Size(75, 23);
            btnAccesoHistorial.TabIndex = 9;
            btnAccesoHistorial.Text = "Historial";
            btnAccesoHistorial.UseVisualStyleBackColor = true;
            btnAccesoHistorial.Click += btnAccesoHistorial_Click;
            // 
            // frmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAccesoHistorial);
            Controls.Add(btnAccesoConsulta);
            Controls.Add(btnAccesoPeluqueria);
            Controls.Add(btnAccesoVacunas);
            Controls.Add(btnCerrar);
            Controls.Add(btnConsultar);
            Controls.Add(btnActualizar);
            Controls.Add(btnNuevoMedico);
            Controls.Add(btnNuevaMascota);
            Controls.Add(btnNuevoCliente);
            Name = "frmMenuPrincipal";
            Text = "frmMenuPrincipal";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNuevoCliente;
        private Button btnNuevaMascota;
        private Button btnNuevoMedico;
        private Button btnActualizar;
        private Button btnConsultar;
        private Button btnCerrar;
        private Button btnAccesoVacunas;
        private Button btnAccesoPeluqueria;
        private Button btnAccesoConsulta;
        private Button btnAccesoHistorial;
    }
}