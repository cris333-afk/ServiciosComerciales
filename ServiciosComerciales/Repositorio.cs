using System;
using System.Collections.Generic;
using System.Text;

namespace ServiciosComerciales
{
    
    public class Repositorio<T>
    {
        private List<T> datos;

        public Repositorio()
        {
            datos = new List<T>();
        }

        public void Agregar(T dato)
        {
            datos.Add(dato);
        }

        public List<T> ObtenerTodos()
        {
            return datos;
        }

        public void Limpiar()
        {
            datos.Clear();
        }
    }
}