namespace proyecto_veterinaria
{
    partial class frmHistorial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHistorial));
            btnHistorialConsultas = new Button();
            btnHistorialVacunas = new Button();
            btnHistorialRecetas = new Button();
            btnHistorialPeluqueria = new Button();
            btnSalir = new Button();
            pictureBox2 = new PictureBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnHistorialConsultas
            // 
            btnHistorialConsultas.Location = new Point(101, 80);
            btnHistorialConsultas.Margin = new Padding(3, 4, 3, 4);
            btnHistorialConsultas.Name = "btnHistorialConsultas";
            btnHistorialConsultas.Size = new Size(86, 31);
            btnHistorialConsultas.TabIndex = 0;
            btnHistorialConsultas.Text = "Consultas";
            btnHistorialConsultas.UseVisualStyleBackColor = true;
            btnHistorialConsultas.Click += btnHistorialConsultas_Click;
            // 
            // btnHistorialVacunas
            // 
            btnHistorialVacunas.Location = new Point(101, 144);
            btnHistorialVacunas.Margin = new Padding(3, 4, 3, 4);
            btnHistorialVacunas.Name = "btnHistorialVacunas";
            btnHistorialVacunas.Size = new Size(86, 31);
            btnHistorialVacunas.TabIndex = 1;
            btnHistorialVacunas.Text = "Vacunas";
            btnHistorialVacunas.UseVisualStyleBackColor = true;
            btnHistorialVacunas.Click += btnHistorialVacunas_Click;
            // 
            // btnHistorialRecetas
            // 
            btnHistorialRecetas.Location = new Point(101, 197);
            btnHistorialRecetas.Margin = new Padding(3, 4, 3, 4);
            btnHistorialRecetas.Name = "btnHistorialRecetas";
            btnHistorialRecetas.Size = new Size(86, 31);
            btnHistorialRecetas.TabIndex = 2;
            btnHistorialRecetas.Text = "Recetas";
            btnHistorialRecetas.UseVisualStyleBackColor = true;
            // 
            // btnHistorialPeluqueria
            // 
            btnHistorialPeluqueria.Location = new Point(101, 251);
            btnHistorialPeluqueria.Margin = new Padding(3, 4, 3, 4);
            btnHistorialPeluqueria.Name = "btnHistorialPeluqueria";
            btnHistorialPeluqueria.Size = new Size(86, 31);
            btnHistorialPeluqueria.TabIndex = 3;
            btnHistorialPeluqueria.Text = "Peluqueria";
            btnHistorialPeluqueria.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(131, 308);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(86, 31);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(57, 299);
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
            label12.Location = new Point(75, 27);
            label12.Name = "label12";
            label12.Size = new Size(128, 38);
            label12.TabIndex = 55;
            label12.Text = "Historial";
            // 
            // frmHistorial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(273, 399);
            Controls.Add(label12);
            Controls.Add(btnSalir);
            Controls.Add(btnHistorialPeluqueria);
            Controls.Add(btnHistorialRecetas);
            Controls.Add(btnHistorialVacunas);
            Controls.Add(btnHistorialConsultas);
            Controls.Add(pictureBox2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmHistorial";
            Text = "frmHistorial";
            Load += frmHistorial_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHistorialConsultas;
        private Button btnHistorialVacunas;
        private Button btnHistorialRecetas;
        private Button btnHistorialPeluqueria;
        private Button btnSalir;
        private PictureBox pictureBox2;
        private Label label12;
    }
}