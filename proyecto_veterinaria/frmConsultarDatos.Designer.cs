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
            btnConPropietario.Location = new Point(103, 71);
            btnConPropietario.Margin = new Padding(3, 4, 3, 4);
            btnConPropietario.Name = "btnConPropietario";
            btnConPropietario.Size = new Size(146, 31);
            btnConPropietario.TabIndex = 0;
            btnConPropietario.Text = "Consultar Propietario";
            btnConPropietario.UseVisualStyleBackColor = true;
            btnConPropietario.Click += btnConPropietario_Click;
            // 
            // btnConMascota
            // 
            btnConMascota.Location = new Point(102, 135);
            btnConMascota.Margin = new Padding(3, 4, 3, 4);
            btnConMascota.Name = "btnConMascota";
            btnConMascota.Size = new Size(136, 31);
            btnConMascota.TabIndex = 1;
            btnConMascota.Text = "Consultar Mascota";
            btnConMascota.UseVisualStyleBackColor = true;
            btnConMascota.Click += btnConMascota_Click;
            // 
            // btnVerConsulta
            // 
            btnVerConsulta.Location = new Point(102, 199);
            btnVerConsulta.Margin = new Padding(3, 4, 3, 4);
            btnVerConsulta.Name = "btnVerConsulta";
            btnVerConsulta.Size = new Size(136, 31);
            btnVerConsulta.TabIndex = 2;
            btnVerConsulta.Text = "Ver Consulta";
            btnVerConsulta.UseVisualStyleBackColor = true;
            btnVerConsulta.Click += btnVerConsulta_Click;
            // 
            // btnVerVacunas
            // 
            btnVerVacunas.Location = new Point(102, 261);
            btnVerVacunas.Margin = new Padding(3, 4, 3, 4);
            btnVerVacunas.Name = "btnVerVacunas";
            btnVerVacunas.Size = new Size(136, 31);
            btnVerVacunas.TabIndex = 3;
            btnVerVacunas.Text = "Ver Vacunas";
            btnVerVacunas.UseVisualStyleBackColor = true;
            btnVerVacunas.Click += btnVerVacunas_Click;
            // 
            // btnVerReceta
            // 
            btnVerReceta.Location = new Point(102, 328);
            btnVerReceta.Margin = new Padding(3, 4, 3, 4);
            btnVerReceta.Name = "btnVerReceta";
            btnVerReceta.Size = new Size(136, 31);
            btnVerReceta.TabIndex = 4;
            btnVerReceta.Text = "Ver Receta";
            btnVerReceta.UseVisualStyleBackColor = true;
            // 
            // btnConPeluqueria
            // 
            btnConPeluqueria.Location = new Point(103, 392);
            btnConPeluqueria.Margin = new Padding(3, 4, 3, 4);
            btnConPeluqueria.Name = "btnConPeluqueria";
            btnConPeluqueria.Size = new Size(145, 31);
            btnConPeluqueria.TabIndex = 5;
            btnConPeluqueria.Text = "Consultar Peluqueria";
            btnConPeluqueria.UseVisualStyleBackColor = true;
            // 
            // btnConMedico
            // 
            btnConMedico.Location = new Point(103, 452);
            btnConMedico.Margin = new Padding(3, 4, 3, 4);
            btnConMedico.Name = "btnConMedico";
            btnConMedico.Size = new Size(136, 31);
            btnConMedico.TabIndex = 6;
            btnConMedico.Text = "Consultar Medico";
            btnConMedico.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(155, 521);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(86, 31);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(83, 509);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(90, 51);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(62, 19);
            label12.Name = "label12";
            label12.Size = new Size(226, 38);
            label12.TabIndex = 55;
            label12.Text = "Consultar Datos";
            label12.Click += label12_Click;
            // 
            // frmConsultarDatos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(335, 600);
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
            Margin = new Padding(3, 4, 3, 4);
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