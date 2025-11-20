namespace proyecto_veterinaria
{
    partial class frmNuevaMascota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNuevaMascota));
            txtBuscarPropietario = new TextBox();
            txtPropNombre = new TextBox();
            txtPropApellido = new TextBox();
            txtNombreMascota = new TextBox();
            txtRaza = new TextBox();
            txtPeso = new TextBox();
            btnBuscarPropietario = new Button();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            cmbTipo = new ComboBox();
            cmbSexo = new ComboBox();
            dtpFechaNacimiento = new DateTimePicker();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            pictureBox2 = new PictureBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtBuscarPropietario
            // 
            txtBuscarPropietario.Location = new Point(298, 48);
            txtBuscarPropietario.Name = "txtBuscarPropietario";
            txtBuscarPropietario.Size = new Size(100, 23);
            txtBuscarPropietario.TabIndex = 0;
            // 
            // txtPropNombre
            // 
            txtPropNombre.Location = new Point(98, 156);
            txtPropNombre.Name = "txtPropNombre";
            txtPropNombre.Size = new Size(100, 23);
            txtPropNombre.TabIndex = 1;
            // 
            // txtPropApellido
            // 
            txtPropApellido.Location = new Point(273, 156);
            txtPropApellido.Name = "txtPropApellido";
            txtPropApellido.Size = new Size(100, 23);
            txtPropApellido.TabIndex = 2;
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.Location = new Point(131, 193);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(242, 23);
            txtNombreMascota.TabIndex = 3;
            // 
            // txtRaza
            // 
            txtRaza.Location = new Point(131, 290);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(100, 23);
            txtRaza.TabIndex = 4;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(131, 319);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(100, 23);
            txtPeso.TabIndex = 5;
            // 
            // btnBuscarPropietario
            // 
            btnBuscarPropietario.Location = new Point(298, 93);
            btnBuscarPropietario.Name = "btnBuscarPropietario";
            btnBuscarPropietario.Size = new Size(75, 23);
            btnBuscarPropietario.TabIndex = 6;
            btnBuscarPropietario.Text = "Buscar";
            btnBuscarPropietario.UseVisualStyleBackColor = true;
            btnBuscarPropietario.Click += btnBuscarPropietario_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(211, 404);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(320, 404);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click_1;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(98, 404);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(131, 230);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 10;
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Location = new Point(131, 261);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(121, 23);
            cmbSexo.TabIndex = 11;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(131, 350);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(189, 56);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 13;
            label1.Text = "Buscar Propietario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 164);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 15;
            label3.Text = "Nombres";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(211, 164);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 16;
            label4.Text = "Apellidos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 201);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 17;
            label5.Text = "Nombre Mascota";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(81, 238);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 18;
            label6.Text = "Tipo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(82, 269);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 19;
            label7.Text = "Sexo";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(82, 298);
            label8.Name = "label8";
            label8.Size = new Size(31, 15);
            label8.TabIndex = 20;
            label8.Text = "Raza";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(81, 327);
            label9.Name = "label9";
            label9.Size = new Size(32, 15);
            label9.TabIndex = 21;
            label9.Text = "Peso";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(26, 356);
            label10.Name = "label10";
            label10.Size = new Size(103, 15);
            label10.TabIndex = 22;
            label10.Text = "Fecha Nacimiento";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(34, 396);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(147, 20);
            label12.Name = "label12";
            label12.Size = new Size(89, 15);
            label12.TabIndex = 55;
            label12.Text = "Nueva Mascota";
            // 
            // frmNuevaMascota
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(416, 454);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(cmbSexo);
            Controls.Add(cmbTipo);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(btnBuscarPropietario);
            Controls.Add(txtPeso);
            Controls.Add(txtRaza);
            Controls.Add(txtNombreMascota);
            Controls.Add(txtPropApellido);
            Controls.Add(txtPropNombre);
            Controls.Add(txtBuscarPropietario);
            Controls.Add(pictureBox2);
            Name = "frmNuevaMascota";
            Text = "frmNuevaMascota";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBuscarPropietario;
        private TextBox txtPropNombre;
        private TextBox txtPropApellido;
        private TextBox txtNombreMascota;
        private TextBox txtRaza;
        private TextBox txtPeso;
        private Button btnBuscarPropietario;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Button btnSalir;
        private ComboBox cmbTipo;
        private ComboBox cmbSexo;
        private DateTimePicker dtpFechaNacimiento;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private PictureBox pictureBox2;
        private Label label12;
    }
}