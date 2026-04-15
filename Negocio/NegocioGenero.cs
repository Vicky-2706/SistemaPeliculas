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
    public class NegocioGenero
    {
        DaoGenero generoDao = new DaoGenero();

        public NegocioGenero() { }

        public List<Genero> ObtenerGeneros()
        {
            return generoDao.ObtenerTodos();
        }

        public DataTable ObtenerTablaGeneros()
        {
            List<Genero> generos = generoDao.ObtenerTodos();
            DataTable tabla = new DataTable();

            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Descripcion", typeof(string));

            foreach (Genero g in generos)
            {
                tabla.Rows.Add(g.getId(), g.getDescripcion());
            }

            return tabla;
        }

        public bool AgregarGenerosXPelicula(List<Genero>generos)
        {
            NegocioPelicula neg = new NegocioPelicula();
            int idPelicula = neg.ObtenerUltimoId();
            return generoDao.AltaGenerosXPelicula(idPelicula, generos);
        }
    }
}
