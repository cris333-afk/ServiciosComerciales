namespace ServiciosComerciales
{
    partial class FrmRegistroServicio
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
            pTelefono = new Panel();
            txtTelefono = new TextBox();
            pCliente = new Panel();
            txtCliente = new TextBox();
            lblTelefono = new Label();
            lblCliente = new Label();
            pServicio = new Panel();
            txtServicio = new TextBox();
            lblServicio = new Label();
            lblFecha = new Label();
            pEstado = new Panel();
            cboEstado = new ComboBox();
            pCosto = new Panel();
            txtCosto = new TextBox();
            lblEstado = new Label();
            lblCosto = new Label();
            pDescripcion = new Panel();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            btnReportes = new Button();
            dtpFecha = new DateTimePicker();
            pTelefono.SuspendLayout();
            pCliente.SuspendLayout();
            pServicio.SuspendLayout();
            pEstado.SuspendLayout();
            pCosto.SuspendLayout();
            pDescripcion.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(15, 28);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(522, 48);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registrar Solicitud de Servicio";
            // 
            // pTelefono
            // 
            pTelefono.BackColor = Color.White;
            pTelefono.Controls.Add(txtTelefono);
            pTelefono.Location = new Point(28, 240);
            pTelefono.Margin = new Padding(4);
            pTelefono.Name = "pTelefono";
            pTelefono.Size = new Size(350, 44);
            pTelefono.TabIndex = 10;
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Location = new Point(4, 15);
            txtTelefono.Margin = new Padding(4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(342, 24);
            txtTelefono.TabIndex = 4;
            // 
            // pCliente
            // 
            pCliente.BackColor = Color.White;
            pCliente.Controls.Add(txtCliente);
            pCliente.Location = new Point(35, 129);
            pCliente.Margin = new Padding(4);
            pCliente.Name = "pCliente";
            pCliente.Size = new Size(350, 44);
            pCliente.TabIndex = 9;
            // 
            // txtCliente
            // 
            txtCliente.BorderStyle = BorderStyle.None;
            txtCliente.Location = new Point(4, 9);
            txtCliente.Margin = new Padding(4);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(339, 24);
            txtCliente.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(28, 200);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(91, 25);
            lblTelefono.TabIndex = 8;
            lblTelefono.Text = "Telefono:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.Location = new Point(28, 100);
            lblCliente.Margin = new Padding(4, 0, 4, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(76, 25);
            lblCliente.TabIndex = 7;
            lblCliente.Text = "Cliente:";
            // 
            // pServicio
            // 
            pServicio.BackColor = Color.White;
            pServicio.Controls.Add(txtServicio);
            pServicio.Location = new Point(31, 362);
            pServicio.Margin = new Padding(4);
            pServicio.Name = "pServicio";
            pServicio.Size = new Size(350, 44);
            pServicio.TabIndex = 12;
            // 
            // txtServicio
            // 
            txtServicio.BorderStyle = BorderStyle.None;
            txtServicio.Location = new Point(4, 15);
            txtServicio.Margin = new Padding(4);
            txtServicio.Name = "txtServicio";
            txtServicio.Size = new Size(343, 24);
            txtServicio.TabIndex = 4;
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicio.Location = new Point(31, 322);
            lblServicio.Margin = new Padding(4, 0, 4, 0);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(154, 25);
            lblServicio.TabIndex = 11;
            lblServicio.Text = "Tipo de Servicio:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(605, 322);
            lblFecha.Margin = new Padding(4, 0, 4, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(66, 25);
            lblFecha.TabIndex = 17;
            lblFecha.Text = "Fecha:";
            // 
            // pEstado
            // 
            pEstado.BackColor = Color.White;
            pEstado.Controls.Add(cboEstado);
            pEstado.Location = new Point(605, 236);
            pEstado.Margin = new Padding(4);
            pEstado.Name = "pEstado";
            pEstado.Size = new Size(350, 44);
            pEstado.TabIndex = 16;
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FlatStyle = FlatStyle.Flat;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Pendiente", "En proceso", "Finalizado" });
            cboEstado.Location = new Point(4, 4);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(343, 33);
            cboEstado.TabIndex = 5;
            // 
            // pCosto
            // 
            pCosto.BackColor = Color.White;
            pCosto.Controls.Add(txtCosto);
            pCosto.Location = new Point(605, 138);
            pCosto.Margin = new Padding(4);
            pCosto.Name = "pCosto";
            pCosto.Size = new Size(350, 44);
            pCosto.TabIndex = 15;
            // 
            // txtCosto
            // 
            txtCosto.BorderStyle = BorderStyle.None;
            txtCosto.Location = new Point(4, 15);
            txtCosto.Margin = new Padding(4);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(339, 24);
            txtCosto.TabIndex = 3;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(605, 200);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(74, 25);
            lblEstado.TabIndex = 14;
            lblEstado.Text = "Estado:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCosto.Location = new Point(605, 100);
            lblCosto.Margin = new Padding(4, 0, 4, 0);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(148, 25);
            lblCosto.TabIndex = 13;
            lblCosto.Text = "Costo Estimado:";
            // 
            // pDescripcion
            // 
            pDescripcion.BackColor = Color.White;
            pDescripcion.Controls.Add(txtDescripcion);
            pDescripcion.Location = new Point(28, 462);
            pDescripcion.Margin = new Padding(4);
            pDescripcion.Name = "pDescripcion";
            pDescripcion.Size = new Size(912, 109);
            pDescripcion.TabIndex = 20;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.None;
            txtDescripcion.Location = new Point(0, 8);
            txtDescripcion.Margin = new Padding(4);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(905, 101);
            txtDescripcion.TabIndex = 4;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(28, 434);
            lblDescripcion.Margin = new Padding(4, 0, 4, 0);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(169, 25);
            lblDescripcion.TabIndex = 19;
            lblDescripcion.Text = "Descripcion breve:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(139, 30, 45);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(112, 640);
            btnGuardar.Margin = new Padding(4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 46);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(64, 64, 64);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(400, 640);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(168, 46);
            btnLimpiar.TabIndex = 22;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.Gray;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(644, 640);
            btnReportes.Margin = new Padding(4);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(168, 46);
            btnReportes.TabIndex = 23;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(609, 370);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(343, 31);
            dtpFecha.TabIndex = 5;
            // 
            // FrmRegistroServicio
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 732);
            Controls.Add(dtpFecha);
            Controls.Add(btnReportes);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(pDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(lblFecha);
            Controls.Add(pEstado);
            Controls.Add(pCosto);
            Controls.Add(lblEstado);
            Controls.Add(lblCosto);
            Controls.Add(pServicio);
            Controls.Add(lblServicio);
            Controls.Add(pTelefono);
            Controls.Add(pCliente);
            Controls.Add(lblTelefono);
            Controls.Add(lblCliente);
            Controls.Add(lblTitulo);
            Margin = new Padding(4);
            Name = "FrmRegistroServicio";
            Text = "FrmRegistroServicio";
            Load += FrmRegistroServicio_Load;
            pTelefono.ResumeLayout(false);
            pTelefono.PerformLayout();
            pCliente.ResumeLayout(false);
            pCliente.PerformLayout();
            pServicio.ResumeLayout(false);
            pServicio.PerformLayout();
            pEstado.ResumeLayout(false);
            pCosto.ResumeLayout(false);
            pCosto.PerformLayout();
            pDescripcion.ResumeLayout(false);
            pDescripcion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Panel pTelefono;
        private TextBox txtTelefono;
        private Panel pCliente;
        private TextBox txtCliente;
        private Label lblTelefono;
        private Label lblCliente;
        private Panel pServicio;
        private TextBox txtServicio;
        private Label lblServicio;
        private Label lblFecha;
        private Panel pEstado;
        private Panel pCosto;
        private TextBox txtCosto;
        private Label lblEstado;
        private Label lblCosto;
        private Panel pDescripcion;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnReportes;
        private ComboBox cboEstado;
        private DateTimePicker dtpFecha;
    }
}