using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace ServiciosComerciales
{
    public static class ExportadorCsv
    {
        public static void ExportarDataGridViewCsv(DataGridView dgvServicios)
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
                    {
                        archivo.Append(";");
                    }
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
                            {
                                archivo.Append(";");
                            }
                        }
                        archivo.AppendLine();
                    }
                }

                File.WriteAllText(guardar.FileName, archivo.ToString(), Encoding.UTF8);
                MessageBox.Show("Archivo exportado correctamente.");
            }
        }
    }
}