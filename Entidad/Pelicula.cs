using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Pelicula
    {
        private int Id;
        private string Nombre;
        private Caja Caja;
        private string Actores;
        private List<Genero> Generos;

        public Pelicula() { }

        public int getId() { return Id; }
        public void setId(int id) { Id = id; }

        public string getNombre() { return Nombre; }
        public void setNombre(string nombre) { Nombre = nombre; }

        public Caja getCaja() { return Caja; }
        public void setCaja(Caja caja) { Caja = caja; }

        public string getActores() { return Actores; }
        public void setActores(string actores) { Actores = actores; }

        public List<Genero> getGenero() { return Generos; }
        public void setGenero(List<Genero> genero) { Generos = genero; }
    }
}
