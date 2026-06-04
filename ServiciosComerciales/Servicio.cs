using System;
using System.Collections.Generic;
using System.Text;

namespace ServiciosComerciales
{
    public class Servicio
    {
        public string Cliente { get; set; }
        public string Telefono { get; set; }
        public string TipoServicio { get; set; }
        public double Costo { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public string ObtenerResumen()
        {
            return Cliente + " - " + TipoServicio + " - " + Estado;
        }
    }
}