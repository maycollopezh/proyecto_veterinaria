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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmActualizarDatos));
            btnModPropietario = new Button();
            btnModMascota = new Button();
            btnModConsulta = new Button();
            btnModVacunas = new Button();
            btnModReceta = new Button();
            btnModPeluqueria = new Button();
            btnModMedico = new Button();
            btnSalir = new Button();
            pictureBox2 = new PictureBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnModPropietario
            // 
            btnModPropietario.Location = new Point(81, 73);
            btnModPropietario.Name = "btnModPropietario";
            btnModPropietario.Size = new Size(137, 23);
            btnModPropietario.TabIndex = 0;
            btnModPropietario.Text = "Modificar Propietario";
            btnModPropietario.UseVisualStyleBackColor = true;
            btnModPropietario.Click += btnModPropietario_Click_1;
            // 
            // btnModMascota
            // 
            btnModMascota.Location = new Point(81, 115);
            btnModMascota.Name = "btnModMascota";
            btnModMascota.Size = new Size(137, 23);
            btnModMascota.TabIndex = 1;
            btnModMascota.Text = "Modificar Mascota";
            btnModMascota.UseVisualStyleBackColor = true;
            btnModMascota.Click += btnModMascota_Click;
            // 
            // btnModConsulta
            // 
            btnModConsulta.Location = new Point(81, 156);
            btnModConsulta.Name = "btnModConsulta";
            btnModConsulta.Size = new Size(137, 23);
            btnModConsulta.TabIndex = 2;
            btnModConsulta.Text = "Modificar Consulta";
            btnModConsulta.UseVisualStyleBackColor = true;
            btnModConsulta.Click += btnModConsulta_Click;
            // 
            // btnModVacunas
            // 
            btnModVacunas.Location = new Point(81, 196);
            btnModVacunas.Name = "btnModVacunas";
            btnModVacunas.Size = new Size(137, 23);
            btnModVacunas.TabIndex = 3;
            btnModVacunas.Text = "Modificar Vacunas";
            btnModVacunas.UseVisualStyleBackColor = true;
            btnModVacunas.Click += btnModVacunas_Click;
            // 
            // btnModReceta
            // 
            btnModReceta.Location = new Point(81, 242);
            btnModReceta.Name = "btnModReceta";
            btnModReceta.Size = new Size(137, 23);
            btnModReceta.TabIndex = 4;
            btnModReceta.Text = "Modificar Receta";
            btnModReceta.UseVisualStyleBackColor = true;
            btnModReceta.Click += btnModReceta_Click;
            // 
            // btnModPeluqueria
            // 
            btnModPeluqueria.Location = new Point(81, 286);
            btnModPeluqueria.Name = "btnModPeluqueria";
            btnModPeluqueria.Size = new Size(137, 23);
            btnModPeluqueria.TabIndex = 5;
            btnModPeluqueria.Text = "Modificar Peluqueria";
            btnModPeluqueria.UseVisualStyleBackColor = true;
            btnModPeluqueria.Click += btnModPeluqueria_Click;
            // 
            // btnModMedico
            // 
            btnModMedico.Location = new Point(81, 330);
            btnModMedico.Name = "btnModMedico";
            btnModMedico.Size = new Size(137, 23);
            btnModMedico.TabIndex = 6;
            btnModMedico.Text = "Modificar Medico";
            btnModMedico.UseVisualStyleBackColor = true;
            btnModMedico.Click += btnModMedico_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(135, 390);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(71, 383);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(107, 36);
            label12.Name = "label12";
            label12.Size = new Size(92, 15);
            label12.TabIndex = 55;
            label12.Text = "Actualizar Datos";
            // 
            // frmActualizarDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(316, 450);
            Controls.Add(label12);
            Controls.Add(btnSalir);
            Controls.Add(pictureBox2);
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
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private PictureBox pictureBox2;
        private Label label12;
    }
}