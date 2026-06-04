using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ServiciosComerciales
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
            this.Load += FrmReportes_Load;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cboFiltroEstado.Items.Clear();
            cboFiltroEstado.Items.Add("Pendiente");
            cboFiltroEstado.Items.Add("En proceso");
            cboFiltroEstado.Items.Add("Finalizado");

            if (cboFiltroEstado.Items.Count > 0)
                cboFiltroEstado.SelectedIndex = 0;

            CargarTabla(DatosGlobales.RepositorioServicios.ObtenerTodos());
        }

        private void CargarTabla(List<Servicio> lista)
        {
            dgvServicios.DataSource = null;
            dgvServicios.DataSource = lista;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string cliente = txtFiltroCliente.Text.Trim().ToLower();
            string estado = cboFiltroEstado.Text;

            List<Servicio> todos = DatosGlobales.RepositorioServicios.ObtenerTodos();
            List<Servicio> filtrados = new List<Servicio>();

            foreach (Servicio servicio in todos)
            {
                bool cumpleCliente = true;
                bool cumpleEstado = true;

                
                if (cliente != "")
                {
                    cumpleCliente = servicio.Cliente.ToLower().Contains(cliente);
                }

                
                if (estado != "")
                {
                    cumpleEstado = servicio.Estado == estado;
                }

                
                if (cumpleCliente && cumpleEstado)
                {
                    filtrados.Add(servicio);
                }
            }

            CargarTabla(filtrados);
        }

        private void FiltrarPorCliente()
        {
            string texto = txtFiltroCliente.Text.Trim().ToLower();
            List<Servicio> todos = DatosGlobales.RepositorioServicios.ObtenerTodos();
            List<Servicio> filtrados = new List<Servicio>();

            foreach (Servicio servicio in todos)
            {
                if (servicio.Cliente != null && servicio.Cliente.ToLower().Contains(texto))
                {
                    filtrados.Add(servicio);
                }
            }

            CargarTabla(filtrados);
        }

        private void FiltrarPorEstado()
        {
            string estado = cboFiltroEstado.Text;
            List<Servicio> todos = DatosGlobales.RepositorioServicios.ObtenerTodos();
            List<Servicio> filtrados = new List<Servicio>();

            foreach (Servicio servicio in todos)
            {
                if (servicio.Estado == estado)
                {
                    filtrados.Add(servicio);
                }
            }

            CargarTabla(filtrados);
        }

        private void btnVerTodo_Click(object sender, EventArgs e)
        {
            CargarTabla(DatosGlobales.RepositorioServicios.ObtenerTodos());
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvServicios.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo CSV (*.csv)|*.csv";
            guardar.FileName = "ReporteServicios.csv";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                StringBuilder archivo = new StringBuilder();

                for (int i = 0; i < dgvServicios.Columns.Count; i++)
                {
                    archivo.Append(dgvServicios.Columns[i].HeaderText);
                    if (i < dgvServicios.Columns.Count - 1)
                        archivo.Append(";");
                }
                archivo.AppendLine();

                foreach (DataGridViewRow fila in dgvServicios.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        for (int i = 0; i < dgvServicios.Columns.Count; i++)
                        {
                            archivo.Append(fila.Cells[i].Value);
                            if (i < dgvServicios.Columns.Count - 1)
                                archivo.Append(";");
                        }
                        archivo.AppendLine();
                    }
                }

                File.WriteAllText(guardar.FileName, archivo.ToString(), Encoding.UTF8);
                MessageBox.Show("Archivo exportado correctamente.");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}