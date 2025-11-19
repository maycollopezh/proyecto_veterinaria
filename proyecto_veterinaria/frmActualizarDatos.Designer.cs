namespace proyecto_veterinaria
{
    partial class frmActualizarDatos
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
            btnModPropietario = new Button();
            btnModMascota = new Button();
            btnModConsulta = new Button();
            btnModVacunas = new Button();
            btnModReceta = new Button();
            btnModPeluqueria = new Button();
            btnModMedico = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // btnModPropietario
            // 
            btnModPropietario.Location = new Point(64, 112);
            btnModPropietario.Name = "btnModPropietario";
            btnModPropietario.Size = new Size(137, 23);
            btnModPropietario.TabIndex = 0;
            btnModPropietario.Text = "Modificar Propietario";
            btnModPropietario.UseVisualStyleBackColor = true;
            btnModPropietario.Click += btnModPropietario_Click_1;
            // 
            // btnModMascota
            // 
            btnModMascota.Location = new Point(232, 112);
            btnModMascota.Name = "btnModMascota";
            btnModMascota.Size = new Size(137, 23);
            btnModMascota.TabIndex = 1;
            btnModMascota.Text = "Modificar Mascota";
            btnModMascota.UseVisualStyleBackColor = true;
            btnModMascota.Click += btnModMascota_Click;
            // 
            // btnModConsulta
            // 
            btnModConsulta.Location = new Point(398, 112);
            btnModConsulta.Name = "btnModConsulta";
            btnModConsulta.Size = new Size(137, 23);
            btnModConsulta.TabIndex = 2;
            btnModConsulta.Text = "Modificar Consulta";
            btnModConsulta.UseVisualStyleBackColor = true;
            btnModConsulta.Click += btnModConsulta_Click;
            // 
            // btnModVacunas
            // 
            btnModVacunas.Location = new Point(570, 112);
            btnModVacunas.Name = "btnModVacunas";
            btnModVacunas.Size = new Size(137, 23);
            btnModVacunas.TabIndex = 3;
            btnModVacunas.Text = "Modificar Vacunas";
            btnModVacunas.UseVisualStyleBackColor = true;
            btnModVacunas.Click += btnModVacunas_Click;
            // 
            // btnModReceta
            // 
            btnModReceta.Location = new Point(64, 325);
            btnModReceta.Name = "btnModReceta";
            btnModReceta.Size = new Size(137, 23);
            btnModReceta.TabIndex = 4;
            btnModReceta.Text = "Modificar Receta";
            btnModReceta.UseVisualStyleBackColor = true;
            btnModReceta.Click += btnModReceta_Click;
            // 
            // btnModPeluqueria
            // 
            btnModPeluqueria.Location = new Point(232, 325);
            btnModPeluqueria.Name = "btnModPeluqueria";
            btnModPeluqueria.Size = new Size(137, 23);
            btnModPeluqueria.TabIndex = 5;
            btnModPeluqueria.Text = "Modificar Peluqueria";
            btnModPeluqueria.UseVisualStyleBackColor = true;
            btnModPeluqueria.Click += btnModPeluqueria_Click;
            // 
            // btnModMedico
            // 
            btnModMedico.Location = new Point(398, 325);
            btnModMedico.Name = "btnModMedico";
            btnModMedico.Size = new Size(137, 23);
            btnModMedico.TabIndex = 6;
            btnModMedico.Text = "Modificar Medico";
            btnModMedico.UseVisualStyleBackColor = true;
            btnModMedico.Click += btnModMedico_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(598, 325);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmActualizarDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnModMedico);
            Controls.Add(btnModPeluqueria);
            Controls.Add(btnModReceta);
            Controls.Add(btnModVacunas);
            Controls.Add(btnModConsulta);
            Controls.Add(btnModMascota);
            Controls.Add(btnModPropietario);
            Name = "frmActualizarDatos";
            Text = "frmActualizarDatos";
            Load += frmActualizarDatos_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnModPropietario;
        private Button btnModMascota;
        private Button btnModConsulta;
        private Button btnModVacunas;
        private Button btnModReceta;
        private Button btnModPeluqueria;
        private Button btnModMedico;
        private Button btnSalir;
    }
}