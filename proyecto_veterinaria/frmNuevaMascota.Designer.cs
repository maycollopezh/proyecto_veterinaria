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
            SuspendLayout();
            // 
            // txtBuscarPropietario
            // 
            txtBuscarPropietario.Location = new Point(146, 59);
            txtBuscarPropietario.Name = "txtBuscarPropietario";
            txtBuscarPropietario.Size = new Size(100, 23);
            txtBuscarPropietario.TabIndex = 0;
            // 
            // txtPropNombre
            // 
            txtPropNombre.Location = new Point(146, 156);
            txtPropNombre.Name = "txtPropNombre";
            txtPropNombre.Size = new Size(100, 23);
            txtPropNombre.TabIndex = 1;
            // 
            // txtPropApellido
            // 
            txtPropApellido.Location = new Point(146, 227);
            txtPropApellido.Name = "txtPropApellido";
            txtPropApellido.Size = new Size(100, 23);
            txtPropApellido.TabIndex = 2;
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.Location = new Point(146, 285);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(100, 23);
            txtNombreMascota.TabIndex = 3;
            // 
            // txtRaza
            // 
            txtRaza.Location = new Point(411, 113);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(100, 23);
            txtRaza.TabIndex = 4;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(411, 156);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(100, 23);
            txtPeso.TabIndex = 5;
            // 
            // btnBuscarPropietario
            // 
            btnBuscarPropietario.Location = new Point(146, 100);
            btnBuscarPropietario.Name = "btnBuscarPropietario";
            btnBuscarPropietario.Size = new Size(75, 23);
            btnBuscarPropietario.TabIndex = 6;
            btnBuscarPropietario.Text = "Buscar";
            btnBuscarPropietario.UseVisualStyleBackColor = true;
            btnBuscarPropietario.Click += btnBuscarPropietario_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(411, 258);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(411, 298);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click_1;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(411, 341);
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
            cmbTipo.Location = new Point(146, 342);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 10;
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Location = new Point(411, 59);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(121, 23);
            cmbSexo.TabIndex = 11;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(411, 210);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 67);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 13;
            label1.Text = "Buscar Propietario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 164);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 15;
            label3.Text = "Nombres";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(56, 235);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 16;
            label4.Text = "Apellidos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 293);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 17;
            label5.Text = "Nombre Mascota";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(56, 350);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 18;
            label6.Text = "Tipo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(345, 67);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 19;
            label7.Text = "Sexo";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(345, 121);
            label8.Name = "label8";
            label8.Size = new Size(31, 15);
            label8.TabIndex = 20;
            label8.Text = "Raza";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(339, 164);
            label9.Name = "label9";
            label9.Size = new Size(32, 15);
            label9.TabIndex = 21;
            label9.Text = "Peso";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(292, 216);
            label10.Name = "label10";
            label10.Size = new Size(103, 15);
            label10.TabIndex = 22;
            label10.Text = "Fecha Nacimiento";
            // 
            // frmNuevaMascota
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Name = "frmNuevaMascota";
            Text = "frmNuevaMascota";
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
    }
}