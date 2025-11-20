namespace proyecto_veterinaria
{
    partial class frmVerConsultas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVerConsultas));
            txtBuscarCodigo = new TextBox();
            btnBuscar = new Button();
            btnVerTodo = new Button();
            btnSalir = new Button();
            label1 = new Label();
            dgvConsultas = new DataGridView();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtBuscarCodigo
            // 
            txtBuscarCodigo.Location = new Point(154, 72);
            txtBuscarCodigo.Name = "txtBuscarCodigo";
            txtBuscarCodigo.Size = new Size(193, 23);
            txtBuscarCodigo.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(529, 71);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Consultar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVerTodo
            // 
            btnVerTodo.Location = new Point(633, 71);
            btnVerTodo.Name = "btnVerTodo";
            btnVerTodo.Size = new Size(75, 23);
            btnVerTodo.TabIndex = 2;
            btnVerTodo.Text = "Ver Todo";
            btnVerTodo.UseVisualStyleBackColor = true;
            btnVerTodo.Click += btnVerTodo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(677, 395);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 79);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 4;
            label1.Text = "Codigo Consulta";
            // 
            // dgvConsultas
            // 
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Location = new Point(35, 124);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.Size = new Size(717, 240);
            dgvConsultas.TabIndex = 5;
            dgvConsultas.CellContentClick += dgvConsultas_CellContentClick;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(614, 386);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(350, 31);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 10;
            label2.Text = "Ver Consultas";
            // 
            // frmVerConsultas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(800, 439);
            Controls.Add(label2);
            Controls.Add(dgvConsultas);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnVerTodo);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarCodigo);
            Controls.Add(pictureBox2);
            Name = "frmVerConsultas";
            Text = "frmVerConsultas";
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBuscarCodigo;
        private Button btnBuscar;
        private Button btnVerTodo;
        private Button btnSalir;
        private Label label1;
        private DataGridView dgvConsultas;
        private PictureBox pictureBox2;
        private Label label2;
    }
}