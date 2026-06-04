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
            pFecha = new Panel();
            txtFecha = new TextBox();
            lblFecha = new Label();
            pEstado = new Panel();
            txtEstado = new TextBox();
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
            pTelefono.SuspendLayout();
            pCliente.SuspendLayout();
            pServicio.SuspendLayout();
            pFecha.SuspendLayout();
            pEstado.SuspendLayout();
            pCosto.SuspendLayout();
            pDescripcion.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(12, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(442, 41);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registrar Solicitud de Servicio";
            // 
            // pTelefono
            // 
            pTelefono.BackColor = Color.White;
            pTelefono.Controls.Add(txtTelefono);
            pTelefono.Location = new Point(22, 192);
            pTelefono.Name = "pTelefono";
            pTelefono.Size = new Size(280, 35);
            pTelefono.TabIndex = 10;
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Location = new Point(3, 12);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PasswordChar = '*';
            txtTelefono.Size = new Size(277, 20);
            txtTelefono.TabIndex = 4;
            // 
            // pCliente
            // 
            pCliente.BackColor = Color.White;
            pCliente.Controls.Add(txtCliente);
            pCliente.Location = new Point(28, 103);
            pCliente.Name = "pCliente";
            pCliente.Size = new Size(280, 35);
            pCliente.TabIndex = 9;
            // 
            // txtCliente
            // 
            txtCliente.BorderStyle = BorderStyle.None;
            txtCliente.Location = new Point(0, 15);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(271, 20);
            txtCliente.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(22, 160);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(74, 20);
            lblTelefono.TabIndex = 8;
            lblTelefono.Text = "Telefono:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.Location = new Point(22, 80);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(61, 20);
            lblCliente.TabIndex = 7;
            lblCliente.Text = "Cliente:";
            // 
            // pServicio
            // 
            pServicio.BackColor = Color.White;
            pServicio.Controls.Add(txtServicio);
            pServicio.Location = new Point(25, 290);
            pServicio.Name = "pServicio";
            pServicio.Size = new Size(280, 35);
            pServicio.TabIndex = 12;
            // 
            // txtServicio
            // 
            txtServicio.BorderStyle = BorderStyle.None;
            txtServicio.Location = new Point(3, 12);
            txtServicio.Name = "txtServicio";
            txtServicio.PasswordChar = '*';
            txtServicio.Size = new Size(277, 20);
            txtServicio.TabIndex = 4;
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicio.Location = new Point(25, 258);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(124, 20);
            lblServicio.TabIndex = 11;
            lblServicio.Text = "Tipo de Servicio:";
            // 
            // pFecha
            // 
            pFecha.BackColor = Color.White;
            pFecha.Controls.Add(txtFecha);
            pFecha.Location = new Point(484, 290);
            pFecha.Name = "pFecha";
            pFecha.Size = new Size(280, 35);
            pFecha.TabIndex = 18;
            // 
            // txtFecha
            // 
            txtFecha.BorderStyle = BorderStyle.None;
            txtFecha.Location = new Point(3, 12);
            txtFecha.Name = "txtFecha";
            txtFecha.PasswordChar = '*';
            txtFecha.Size = new Size(277, 20);
            txtFecha.TabIndex = 4;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(484, 258);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(53, 20);
            lblFecha.TabIndex = 17;
            lblFecha.Text = "Fecha:";
            // 
            // pEstado
            // 
            pEstado.BackColor = Color.White;
            pEstado.Controls.Add(txtEstado);
            pEstado.Location = new Point(484, 189);
            pEstado.Name = "pEstado";
            pEstado.Size = new Size(280, 35);
            pEstado.TabIndex = 16;
            // 
            // txtEstado
            // 
            txtEstado.BorderStyle = BorderStyle.None;
            txtEstado.Location = new Point(3, 12);
            txtEstado.Name = "txtEstado";
            txtEstado.PasswordChar = '*';
            txtEstado.Size = new Size(277, 20);
            txtEstado.TabIndex = 4;
            // 
            // pCosto
            // 
            pCosto.BackColor = Color.White;
            pCosto.Controls.Add(txtCosto);
            pCosto.Location = new Point(484, 110);
            pCosto.Name = "pCosto";
            pCosto.Size = new Size(280, 35);
            pCosto.TabIndex = 15;
            // 
            // txtCosto
            // 
            txtCosto.BorderStyle = BorderStyle.None;
            txtCosto.Location = new Point(3, 12);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(271, 20);
            txtCosto.TabIndex = 3;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(484, 160);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(60, 20);
            lblEstado.TabIndex = 14;
            lblEstado.Text = "Estado:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCosto.Location = new Point(484, 80);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(122, 20);
            lblCosto.TabIndex = 13;
            lblCosto.Text = "Costo Estimado:";
            // 
            // pDescripcion
            // 
            pDescripcion.BackColor = Color.White;
            pDescripcion.Controls.Add(txtDescripcion);
            pDescripcion.Location = new Point(22, 370);
            pDescripcion.Name = "pDescripcion";
            pDescripcion.Size = new Size(730, 87);
            pDescripcion.TabIndex = 20;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.None;
            txtDescripcion.Location = new Point(0, 6);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PasswordChar = '*';
            txtDescripcion.Size = new Size(724, 81);
            txtDescripcion.TabIndex = 4;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(22, 347);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(137, 20);
            lblDescripcion.TabIndex = 19;
            lblDescripcion.Text = "Descripcion breve:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(139, 30, 45);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(90, 512);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(128, 37);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(64, 64, 64);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(320, 512);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(134, 37);
            btnLimpiar.TabIndex = 22;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.Gray;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(515, 512);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(134, 37);
            btnReportes.TabIndex = 23;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            // 
            // FrmRegistroServicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(872, 586);
            Controls.Add(btnReportes);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(pDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(pFecha);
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
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmRegistroServicio";
            Text = "FrmRegistroServicio";
            Load += FrmRegistroServicio_Load;
            pTelefono.ResumeLayout(false);
            pTelefono.PerformLayout();
            pCliente.ResumeLayout(false);
            pCliente.PerformLayout();
            pServicio.ResumeLayout(false);
            pServicio.PerformLayout();
            pFecha.ResumeLayout(false);
            pFecha.PerformLayout();
            pEstado.ResumeLayout(false);
            pEstado.PerformLayout();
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
        private Panel pFecha;
        private TextBox txtFecha;
        private Label lblFecha;
        private Panel pEstado;
        private TextBox txtEstado;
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
    }
}