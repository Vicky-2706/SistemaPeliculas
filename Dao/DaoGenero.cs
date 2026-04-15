using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;
using System.Data;
using System.Data.SqlClient;

namespace Dao
{
    public class DaoGenero
    {
        private accesoDatos acceso = new accesoDatos();
        private string consulta;

        public DaoGenero(){}

        public List<Genero> ObtenerTodos()
        {
            consulta = "SELECT id_gen, descripcion_gen FROM generos ORDER BY id_gen";
            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            List<Genero> generos = new List<Genero>();

            while (reader.Read())
            {
                Genero genero = new Genero();
                genero.setId((int)reader["id_gen"]);
                genero.setDescripcion((string)reader["descripcion_gen"]);
                generos.Add(genero);
            }
            reader.Close();
            return generos;
        }

        public List<Genero> ObtenerGenerosXPelicula(int id)
        {
            consulta = "SELECT id_gen, descripcion_gen FROM generos " + 
                "INNER JOIN generosxpeliculas ON Generos.id_gen = generosxpeliculas.id_genero "+
                "INNER JOIN peliculas ON generosxpeliculas.id_pelicula = peliculas.id_pel "+
                "WHERE peliculas.id_pel = " + id;
            List<Genero> lista = new List<Genero>();
            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            while (reader.Read())
            {
                Genero genero = new Genero();
                genero.setId((int)reader["id_gen"]);
                genero.setDescripcion((string)reader["descripcion_gen"]);
                lista.Add(genero);
            }
            return lista;
        }

        public bool AltaGenerosXPelicula(int id, List<Genero> generos)
        {
            consulta = "INSERT INTO generosxpeliculas(id_pelicula, id_genero) VALUES (@id, @genero)";//+id +","+ generos[0].getId() +")";

            foreach (Genero genero in generos)
            {
                List<SqlParameter> parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@id", id),
                    new SqlParameter("@genero", genero.getId())
                };

                if (!acceso.ejecutarSinDevolucion(consulta, parametros))
                {
                    return false;
                }
            }

            return true;
        }

        public bool Alta(string descripcion)
        {
            consulta = "INSERT INTO generos(descripcion_gen) VALUES (@descripcion)";
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@descripcion", descripcion),
            };
            return acceso.ejecutarSinDevolucion(consulta, parametros);
        }

        public bool Baja(int id)
        {
            consulta = "UPDATE generos SET estado_gen = 0 WHERE id_gen = @id";
            SqlParameter parametros = new SqlParameter("@id", id);

            return acceso.ejecutarSinDevolucion(consulta, parametros);
        }

        public bool Modificacion(string descripcion, int id)
        {
            consulta = "UPDATE generos SET descripcion_gen = @descripcion WHERE id_gen = @id";
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@descripcion", descripcion),
                new SqlParameter("@id", id),
            };
            return acceso.ejecutarSinDevolucion(consulta, parametros);
        }
    }
}
