using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Genero
    {
        private int id;
        private string descripcion;

        public Genero() { }

        public Genero(int id, string descripcion)
        {
            this.id = id;
            this.descripcion = descripcion;
        }

        public void setId(int id) { this.id = id; }

        public int getId() { return id; }

        public void setDescripcion(string descripcion) { this.descripcion = descripcion; }

        public string getDescripcion() { return descripcion; }


        public override string ToString()
        {
            return descripcion;
        }
    }
}
