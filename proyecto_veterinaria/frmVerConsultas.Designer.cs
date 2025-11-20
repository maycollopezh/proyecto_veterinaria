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
            txtBuscarCodigo.Location = new Point(176, 96);
            txtBuscarCodigo.Margin = new Padding(3, 4, 3, 4);
            txtBuscarCodigo.Name = "txtBuscarCodigo";
            txtBuscarCodigo.Size = new Size(220, 27);
            txtBuscarCodigo.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(605, 95);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(86, 31);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Consultar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVerTodo
            // 
            btnVerTodo.Location = new Point(723, 95);
            btnVerTodo.Margin = new Padding(3, 4, 3, 4);
            btnVerTodo.Name = "btnVerTodo";
            btnVerTodo.Size = new Size(86, 31);
            btnVerTodo.TabIndex = 2;
            btnVerTodo.Text = "Ver Todo";
            btnVerTodo.UseVisualStyleBackColor = true;
            btnVerTodo.Click += btnVerTodo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(774, 527);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(86, 31);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 105);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 4;
            label1.Text = "Codigo Consulta";
            // 
            // dgvConsultas
            // 
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Location = new Point(40, 165);
            dgvConsultas.Margin = new Padding(3, 4, 3, 4);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.RowHeadersWidth = 51;
            dgvConsultas.Size = new Size(819, 320);
            dgvConsultas.TabIndex = 5;
            dgvConsultas.CellContentClick += dgvConsultas_CellContentClick;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(702, 515);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(90, 51);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            label2.Location = new Point(372, 34);
            label2.Name = "label2";
            label2.Size = new Size(194, 38);
            label2.TabIndex = 10;
            label2.Text = "Ver Consultas";
            // 
            // frmVerConsultas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(914, 585);
            Controls.Add(label2);
            Controls.Add(dgvConsultas);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnVerTodo);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarCodigo);
            Controls.Add(pictureBox2);
            Margin = new Padding(3, 4, 3, 4);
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