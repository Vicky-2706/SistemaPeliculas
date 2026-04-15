using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Dao;
using Entidad;

namespace Negocio
{
    public class NegocioPelicula
    {
        DaoPelicula peliculaDao = new DaoPelicula();
        Pelicula pelicula = new Pelicula();

        public NegocioPelicula() { }

        public bool InsertarPelicula(int id, string nombre, Caja caja, string actores, List<Genero> generos)
        {
            Pelicula pelicula = new Pelicula();
            pelicula.setId(id);
            pelicula.setNombre(nombre);
            pelicula.setCaja(caja);
            pelicula.setActores(actores);
            pelicula.setGenero(generos);
            return peliculaDao.Alta(pelicula);
        }

        public bool BajaPelicula(string id)
        {
            return peliculaDao.Baja(id);
        }

        public DataTable ObtenerPeliculas()
        {
            List<Pelicula> peliculas = peliculaDao.ObtenerPeliculas();

            DataTable tabla = new DataTable();

            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Título", typeof(string));
            tabla.Columns.Add("Caja", typeof(Caja));
            tabla.Columns.Add("Actores", typeof(string));
            tabla.Columns.Add("Generos", typeof(string));

            foreach(Pelicula p in peliculas)
            {
                string generos = p.getGenero() != null
                                    ? string.Join(", ", p.getGenero().Select(g => g.ToString())) //TRUE -> SI NO ESTA VACIO
                                    : ""; // FALSE
                // dt.Rows.Add(peli.Id, peli.Nombre, cajaStr, peli.Actores, generosStr);
                tabla.Rows.Add(p.getId(), p.getNombre(), p.getCaja(), p.getActores(), generos);
            }

            return tabla;
        }

        public DataTable ObtenerPeliculasPorGenero(int genero)
        {
            return peliculaDao.ObtenerPeliculasPorGenero(genero);
        }

        public DataTable BuscarPeliculas(string busqueda)
        {
            List<Pelicula> peliculas = peliculaDao.BuscarPeliculas(busqueda);
            Console.WriteLine("REGISTROS: " + peliculas.Count());

            DataTable tabla = new DataTable();

            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Título", typeof(string));
            tabla.Columns.Add("Caja", typeof(Caja));
            tabla.Columns.Add("Actores", typeof(string));
            tabla.Columns.Add("Generos", typeof(string));

            foreach (Pelicula p in peliculas)
            {
                string generos = p.getGenero() != null
                                    ? string.Join(", ", p.getGenero().Select(g => g.ToString())) //TRUE -> SI NO ESTA VACIO
                                    : ""; // FALSE
                // dt.Rows.Add(peli.Id, peli.Nombre, cajaStr, peli.Actores, generosStr);
                tabla.Rows.Add(p.getId(), p.getNombre(), p.getCaja(), p.getActores(), generos);
            }
            return tabla;
        }

        public int ObtenerUltimoId()
        {
            int id = peliculaDao.ObtenerUltimoId();
            return id;
        }

        public string NuevoId()
        {
            int id = peliculaDao.ObtenerUltimoId() + 1;
            string idStr = id.ToString();
            return idStr;
        }
    }
}
