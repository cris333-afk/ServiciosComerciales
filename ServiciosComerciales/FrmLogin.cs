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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.Load += FrmLogin_Load;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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


        private void FrmLogin_Load(object sender, EventArgs e)
        {
            RedondearControl(panel1, 30);
            RedondearControl(panel2, 20);
            RedondearControl(btnIngresar, 20);
            RedondearControl(btnSalir, 20);

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() == "admin" && txtContrasena.Text == "1234")
            {
                MessageBox.Show("Acceso exitoso al sistema.");


                this.Hide();
                FrmRegistroServicio registro = new FrmRegistroServicio();
                registro.ShowDialog();

                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Intente de nuevo.");
            }

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
