using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace ServiciosComerciales
{
    public partial class FrmRegistroServicio : Form
    {
        public FrmRegistroServicio()
        {
            InitializeComponent();
            this.Load += FrmRegistroServicio_Load;
        }

        private void RedondearControl(Control control, int radio)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, control.Height - radio, radio, radio, 90, 90);

            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void FrmRegistroServicio_Load(object sender, EventArgs e)
        {
            RedondearControl(pCliente, 15);
            RedondearControl(pTelefono, 15);
            RedondearControl(pServicio, 15);
            RedondearControl(pCosto, 15);
            RedondearControl(pEstado, 15);
            RedondearControl(pDescripcion, 15);
            RedondearControl(btnGuardar, 20);
            RedondearControl(btnLimpiar, 20);
            RedondearControl(btnReportes, 20);
        }

        private void FrmRegistroServicio_Load_1(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Servicio servicio = new Servicio();

                servicio.Cliente = txtCliente.Text;
                servicio.Telefono = txtTelefono.Text;
                servicio.TipoServicio = txtServicio.Text;
                servicio.Costo = double.Parse(txtCosto.Text);
                servicio.Estado = cboEstado.Text;
                servicio.Fecha = dtpFecha.Value;
                servicio.Descripcion = txtDescripcion.Text;

                DatosGlobales.RepositorioServicios.Agregar(servicio);

                MessageBox.Show("Servicio guardado correctamente");

                LimpiarCampos();
            }
            catch
            {
                MessageBox.Show("Error al guardar. Verifique los datos.");
            }
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }


        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

       
        private void LimpiarCampos()
        {
            txtCliente.Clear();
            txtTelefono.Clear();
            txtServicio.Clear();
            txtCosto.Clear();
            cboEstado.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;
            txtDescripcion.Clear();
        }
    }
}