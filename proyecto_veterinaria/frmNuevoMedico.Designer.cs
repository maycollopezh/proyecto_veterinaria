namespace proyecto_veterinaria
{
    partial class frmNuevoMedico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNuevoMedico));
            txtIdMedico = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtDireccion = new TextBox();
            txtMunicipio = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            cmbDepartamento = new ComboBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            pictureBox2 = new PictureBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtIdMedico
            // 
            txtIdMedico.Location = new Point(129, 78);
            txtIdMedico.Name = "txtIdMedico";
            txtIdMedico.Size = new Size(100, 23);
            txtIdMedico.TabIndex = 0;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(129, 114);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(142, 23);
            txtNombres.TabIndex = 1;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(129, 149);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(142, 23);
            txtApellidos.TabIndex = 2;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(129, 183);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(235, 23);
            txtDireccion.TabIndex = 3;
            // 
            // txtMunicipio
            // 
            txtMunicipio.Location = new Point(130, 254);
            txtMunicipio.Name = "txtMunicipio";
            txtMunicipio.Size = new Size(120, 23);
            txtMunicipio.TabIndex = 4;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(129, 289);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(235, 23);
            txtCorreo.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(129, 327);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 6;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.FormattingEnabled = true;
            cmbDepartamento.Location = new Point(129, 218);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new Size(121, 23);
            cmbDepartamento.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(195, 401);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(307, 401);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(80, 401);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 86);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 11;
            label1.Text = "ID Medico";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 122);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 12;
            label2.Text = "Nombres";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 157);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 13;
            label3.Text = "Apellidos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 191);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 14;
            label4.Text = "Dirección";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 226);
            label5.Name = "label5";
            label5.Size = new Size(83, 15);
            label5.TabIndex = 15;
            label5.Text = "Departamento";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 262);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 16;
            label6.Text = "Municipio";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(71, 297);
            label7.Name = "label7";
            label7.Size = new Size(43, 15);
            label7.TabIndex = 17;
            label7.Text = "Correo";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(61, 335);
            label8.Name = "label8";
            label8.Size = new Size(53, 15);
            label8.TabIndex = 18;
            label8.Text = "Telefono";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(17, 392);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(156, 37);
            label12.Name = "label12";
            label12.Size = new Size(85, 15);
            label12.TabIndex = 55;
            label12.Text = "Nuevo Médico";
            // 
            // frmNuevoMedico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(431, 450);
            Controls.Add(label12);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(cmbDepartamento);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtMunicipio);
            Controls.Add(txtDireccion);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtIdMedico);
            Controls.Add(pictureBox2);
            Name = "frmNuevoMedico";
            Text = "frmNuevoMedico";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIdMedico;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtDireccion;
        private TextBox txtMunicipio;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private ComboBox cmbDepartamento;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private PictureBox pictureBox2;
        private Label label12;
    }
}