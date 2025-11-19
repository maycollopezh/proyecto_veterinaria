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
            txtBuscarCodigo = new TextBox();
            btnBuscar = new Button();
            btnVerTodo = new Button();
            btnSalir = new Button();
            label1 = new Label();
            dgvConsultas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            SuspendLayout();
            // 
            // txtBuscarCodigo
            // 
            txtBuscarCodigo.Location = new Point(173, 68);
            txtBuscarCodigo.Name = "txtBuscarCodigo";
            txtBuscarCodigo.Size = new Size(100, 23);
            txtBuscarCodigo.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(323, 67);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Consultar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVerTodo
            // 
            btnVerTodo.Location = new Point(470, 67);
            btnVerTodo.Name = "btnVerTodo";
            btnVerTodo.Size = new Size(75, 23);
            btnVerTodo.TabIndex = 2;
            btnVerTodo.Text = "Ver Todo";
            btnVerTodo.UseVisualStyleBackColor = true;
            btnVerTodo.Click += btnVerTodo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(635, 67);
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
            label1.Location = new Point(54, 75);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 4;
            label1.Text = "Codigo Consulta";
            // 
            // dgvConsultas
            // 
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Location = new Point(173, 151);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.Size = new Size(442, 201);
            dgvConsultas.TabIndex = 5;
            dgvConsultas.CellContentClick += dgvConsultas_CellContentClick;
            // 
            // frmVerConsultas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvConsultas);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnVerTodo);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarCodigo);
            Name = "frmVerConsultas";
            Text = "frmVerConsultas";
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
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
    }
}