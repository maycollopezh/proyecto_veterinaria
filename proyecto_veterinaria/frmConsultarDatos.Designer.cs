namespace proyecto_veterinaria
{
    partial class frmConsultarDatos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsultarDatos));
            btnConPropietario = new Button();
            btnConMascota = new Button();
            btnVerConsulta = new Button();
            btnVerVacunas = new Button();
            btnVerReceta = new Button();
            btnConPeluqueria = new Button();
            btnConMedico = new Button();
            btnSalir = new Button();
            pictureBox2 = new PictureBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnConPropietario
            // 
            btnConPropietario.Location = new Point(90, 53);
            btnConPropietario.Name = "btnConPropietario";
            btnConPropietario.Size = new Size(128, 23);
            btnConPropietario.TabIndex = 0;
            btnConPropietario.Text = "Consultar Propietario";
            btnConPropietario.UseVisualStyleBackColor = true;
            btnConPropietario.Click += btnConPropietario_Click;
            // 
            // btnConMascota
            // 
            btnConMascota.Location = new Point(89, 101);
            btnConMascota.Name = "btnConMascota";
            btnConMascota.Size = new Size(119, 23);
            btnConMascota.TabIndex = 1;
            btnConMascota.Text = "Consultar Mascota";
            btnConMascota.UseVisualStyleBackColor = true;
            btnConMascota.Click += btnConMascota_Click;
            // 
            // btnVerConsulta
            // 
            btnVerConsulta.Location = new Point(89, 149);
            btnVerConsulta.Name = "btnVerConsulta";
            btnVerConsulta.Size = new Size(119, 23);
            btnVerConsulta.TabIndex = 2;
            btnVerConsulta.Text = "Ver Consulta";
            btnVerConsulta.UseVisualStyleBackColor = true;
            btnVerConsulta.Click += btnVerConsulta_Click;
            // 
            // btnVerVacunas
            // 
            btnVerVacunas.Location = new Point(89, 196);
            btnVerVacunas.Name = "btnVerVacunas";
            btnVerVacunas.Size = new Size(119, 23);
            btnVerVacunas.TabIndex = 3;
            btnVerVacunas.Text = "Ver Vacunas";
            btnVerVacunas.UseVisualStyleBackColor = true;
            btnVerVacunas.Click += btnVerVacunas_Click;
            // 
            // btnVerReceta
            // 
            btnVerReceta.Location = new Point(89, 246);
            btnVerReceta.Name = "btnVerReceta";
            btnVerReceta.Size = new Size(119, 23);
            btnVerReceta.TabIndex = 4;
            btnVerReceta.Text = "Ver Receta";
            btnVerReceta.UseVisualStyleBackColor = true;
            // 
            // btnConPeluqueria
            // 
            btnConPeluqueria.Location = new Point(90, 294);
            btnConPeluqueria.Name = "btnConPeluqueria";
            btnConPeluqueria.Size = new Size(127, 23);
            btnConPeluqueria.TabIndex = 5;
            btnConPeluqueria.Text = "Consultar Peluqueria";
            btnConPeluqueria.UseVisualStyleBackColor = true;
            // 
            // btnConMedico
            // 
            btnConMedico.Location = new Point(90, 339);
            btnConMedico.Name = "btnConMedico";
            btnConMedico.Size = new Size(119, 23);
            btnConMedico.TabIndex = 6;
            btnConMedico.Text = "Consultar Medico";
            btnConMedico.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(136, 391);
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
            pictureBox2.Location = new Point(73, 382);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(107, 25);
            label12.Name = "label12";
            label12.Size = new Size(91, 15);
            label12.TabIndex = 55;
            label12.Text = "Consultar Datos";
            // 
            // frmConsultarDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(293, 450);
            Controls.Add(label12);
            Controls.Add(btnSalir);
            Controls.Add(btnConMedico);
            Controls.Add(btnConPeluqueria);
            Controls.Add(btnVerReceta);
            Controls.Add(btnVerVacunas);
            Controls.Add(btnVerConsulta);
            Controls.Add(btnConMascota);
            Controls.Add(btnConPropietario);
            Controls.Add(pictureBox2);
            Name = "frmConsultarDatos";
            Text = "frmConsultarDatos";
            Load += frmConsultarDatos_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConPropietario;
        private Button btnConMascota;
        private Button btnVerConsulta;
        private Button btnVerVacunas;
        private Button btnVerReceta;
        private Button btnConPeluqueria;
        private Button btnConMedico;
        private Button btnSalir;
        private PictureBox pictureBox2;
        private Label label12;
    }
}