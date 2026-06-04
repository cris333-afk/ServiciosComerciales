namespace ServiciosComerciales
{
    partial class FrmReportes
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
            lblTitulo = new Label();
            dgvServicios = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            txtFiltroCliente = new TextBox();
            cboFiltroEstado = new ComboBox();
            btnExportarExcel = new Button();
            btnFiltrar = new Button();
            btnVerTodo = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(60, 42);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(465, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reportes de servicios";
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.BackgroundColor = SystemColors.Control;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.GridColor = SystemColors.InactiveBorder;
            dgvServicios.Location = new Point(60, 309);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersWidth = 62;
            dgvServicios.Size = new Size(1007, 248);
            dgvServicios.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(60, 141);
            label1.Name = "label1";
            label1.Size = new Size(199, 38);
            label1.TabIndex = 2;
            label1.Text = "Filtrar cliente:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(326, 141);
            label2.Name = "label2";
            label2.Size = new Size(199, 38);
            label2.TabIndex = 3;
            label2.Text = "Filtrar estado:";
            // 
            // txtFiltroCliente
            // 
            txtFiltroCliente.BorderStyle = BorderStyle.FixedSingle;
            txtFiltroCliente.ForeColor = SystemColors.WindowText;
            txtFiltroCliente.Location = new Point(60, 199);
            txtFiltroCliente.Multiline = true;
            txtFiltroCliente.Name = "txtFiltroCliente";
            txtFiltroCliente.Size = new Size(222, 33);
            txtFiltroCliente.TabIndex = 5;
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Items.AddRange(new object[] { "Pendiente", "En proceso", "Finalizado" });
            cboFiltroEstado.Location = new Point(326, 198);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(214, 33);
            cboFiltroEstado.TabIndex = 6;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.BackColor = Color.FromArgb(139, 30, 45);
            btnExportarExcel.FlatStyle = FlatStyle.Flat;
            btnExportarExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.ForeColor = Color.White;
            btnExportarExcel.Location = new Point(326, 598);
            btnExportarExcel.Margin = new Padding(4);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(160, 46);
            btnExportarExcel.TabIndex = 22;
            btnExportarExcel.Text = "Exportar Excel";
            btnExportarExcel.UseVisualStyleBackColor = false;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(64, 64, 64);
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(626, 190);
            btnFiltrar.Margin = new Padding(4);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(168, 46);
            btnFiltrar.TabIndex = 23;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnVerTodo
            // 
            btnVerTodo.BackColor = Color.Gray;
            btnVerTodo.FlatStyle = FlatStyle.Flat;
            btnVerTodo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerTodo.ForeColor = Color.White;
            btnVerTodo.Location = new Point(859, 190);
            btnVerTodo.Margin = new Padding(4);
            btnVerTodo.Name = "btnVerTodo";
            btnVerTodo.Size = new Size(168, 46);
            btnVerTodo.TabIndex = 24;
            btnVerTodo.Text = "Ver todo";
            btnVerTodo.UseVisualStyleBackColor = false;
            btnVerTodo.Click += btnVerTodo_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(64, 64, 64);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(575, 598);
            btnCerrar.Margin = new Padding(4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(168, 46);
            btnCerrar.TabIndex = 25;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1136, 679);
            Controls.Add(btnCerrar);
            Controls.Add(btnVerTodo);
            Controls.Add(btnFiltrar);
            Controls.Add(btnExportarExcel);
            Controls.Add(cboFiltroEstado);
            Controls.Add(txtFiltroCliente);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvServicios);
            Controls.Add(lblTitulo);
            Name = "FrmReportes";
            Text = "FrmReportes";
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvServicios;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox txtFiltroCliente;
        private ComboBox cboFiltroEstado;
        private Button btnExportarExcel;
        private Button btnFiltrar;
        private Button btnVerTodo;
        private Button btnCerrar;
    }
}