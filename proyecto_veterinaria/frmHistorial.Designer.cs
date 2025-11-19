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
            btnHistorialConsultas = new Button();
            btnHistorialVacunas = new Button();
            btnHistorialRecetas = new Button();
            btnHistorialPeluqueria = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // btnHistorialConsultas
            // 
            btnHistorialConsultas.Location = new Point(281, 166);
            btnHistorialConsultas.Name = "btnHistorialConsultas";
            btnHistorialConsultas.Size = new Size(75, 23);
            btnHistorialConsultas.TabIndex = 0;
            btnHistorialConsultas.Text = "Consultas";
            btnHistorialConsultas.UseVisualStyleBackColor = true;
            btnHistorialConsultas.Click += btnHistorialConsultas_Click;
            // 
            // btnHistorialVacunas
            // 
            btnHistorialVacunas.Location = new Point(430, 166);
            btnHistorialVacunas.Name = "btnHistorialVacunas";
            btnHistorialVacunas.Size = new Size(75, 23);
            btnHistorialVacunas.TabIndex = 1;
            btnHistorialVacunas.Text = "Vacunas";
            btnHistorialVacunas.UseVisualStyleBackColor = true;
            btnHistorialVacunas.Click += btnHistorialVacunas_Click;
            // 
            // btnHistorialRecetas
            // 
            btnHistorialRecetas.Location = new Point(220, 255);
            btnHistorialRecetas.Name = "btnHistorialRecetas";
            btnHistorialRecetas.Size = new Size(75, 23);
            btnHistorialRecetas.TabIndex = 2;
            btnHistorialRecetas.Text = "Recetas";
            btnHistorialRecetas.UseVisualStyleBackColor = true;
            // 
            // btnHistorialPeluqueria
            // 
            btnHistorialPeluqueria.Location = new Point(357, 255);
            btnHistorialPeluqueria.Name = "btnHistorialPeluqueria";
            btnHistorialPeluqueria.Size = new Size(75, 23);
            btnHistorialPeluqueria.TabIndex = 3;
            btnHistorialPeluqueria.Text = "Peluqueria";
            btnHistorialPeluqueria.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(500, 255);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmHistorial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnHistorialPeluqueria);
            Controls.Add(btnHistorialRecetas);
            Controls.Add(btnHistorialVacunas);
            Controls.Add(btnHistorialConsultas);
            Name = "frmHistorial";
            Text = "frmHistorial";
            Load += frmHistorial_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnHistorialConsultas;
        private Button btnHistorialVacunas;
        private Button btnHistorialRecetas;
        private Button btnHistorialPeluqueria;
        private Button btnSalir;
    }
}