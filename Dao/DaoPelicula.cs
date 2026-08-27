using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Entidad;

namespace Dao
{
    public class DaoPelicula
    {
        private accesoDatos acceso = new accesoDatos();
        private string consulta;

        public DaoPelicula() { }

        public bool Alta(Pelicula pelicula)
        {
            consulta = "INSERT INTO peliculas (nombre_pel, caja_pel, actores_pel) VALUES(@nombrePel, @cajaPel, @actoresPel)";
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@nombrePel", pelicula.getNombre()),
                new SqlParameter("@cajaPel", pelicula.getCaja().getId()),
                new SqlParameter("@actoresPel", pelicula.getActores()),
            };
            return acceso.ejecutarSinDevolucion(consulta, parametros);
        }

        public bool Baja(string id)
        {
            SqlParameter parametro = new SqlParameter("@id", id);
            consulta = "UPDATE peliculas SET estado_pel=0 WHERE id_pel=@id";
            return acceso.ejecutarSinDevolucion(consulta, parametro);
        }

        public List<Pelicula> ObtenerPeliculas()
        {
            /*String nombreTabla = "Peliculas";
             consulta = "SELECT Id_pel AS Id, Nombre_pel AS Nombre, " +
                "Caja_pel AS Caja, Cajas.Descripcion_C AS Descripcion_Caja, " +
                "Actores_pel AS Actores, STRING_AGG(Generos.Descripcion_G,', ') AS Generos FROM Peliculas " +
                "INNER JOIN Cajas ON Peliculas.Caja_pel = Cajas.Numero_C " +
                "INNER JOIN PeliculasxGeneros ON Peliculas.Id_pel = PeliculasxGeneros.Id_P_PxG " +
                "INNER JOIN Generos ON PeliculasxGeneros.Id_G_PxG = Generos.Id_G " +
                "GROUP BY Id_pel, Nombre_pel, Caja_pel, Cajas.Descripcion_C, Actores_pel";*/
            //return acceso.ObtenerTabla(nombreTabla, consulta);
            

            consulta = "SELECT id_pel, nombre_pel, caja_pel, cajas.descripcion_caja, actores_pel FROM peliculas "+
                "INNER JOIN cajas ON peliculas.caja_pel = cajas.numero_caja " +
                "GROUP BY id_pel, nombre_pel, caja_pel, cajas.descripcion_caja, actores_pel";

            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            List<Pelicula> peliculas = new List<Pelicula>();
            while (reader.Read())
            {
                Pelicula pelicula = new Pelicula();
                pelicula.setId((int)reader["id_pel"]);
                pelicula.setNombre((string)reader["nombre_pel"]);
                Caja caja = new Caja();
                    caja.setId((int)reader["caja_pel"]);
                    caja.setDescripcion((string)reader["descripcion_caja"]);
                pelicula.setCaja(caja);
                pelicula.setActores((string)reader["actores_pel"]);
                DaoGenero daoGenero = new DaoGenero();
                    List<Genero> generos = daoGenero.ObtenerGenerosXPelicula(pelicula.getId());
                pelicula.setGenero(generos);
                peliculas.Add(pelicula);
            }
            reader.Close();
            return peliculas;
        }

        public DataTable ObtenerPeliculasPorGenero(int genero)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosGenero(ref comando, genero);
            return acceso.EjecutarProcedimientoAlmacenado(comando, "SP_ObtenerPeliculasXGeneros");
        }

        private void ArmarParametrosGenero(ref SqlCommand Comando, int genero)
        {
            SqlParameter SqlParametros = new SqlParameter();
            SqlParametros = Comando.Parameters.Add("@IdGenero", SqlDbType.Int);
            SqlParametros.Value = genero;
        }

        public List<Pelicula> BuscarPeliculas(string busqueda)
        {
            /*consulta = "SELECT Id_pel AS Id, Nombre_pel AS Nombre, "+
                "CAST(Caja_pel AS varchar(2)) + ' -  ' + Cajas.Descripcion_C AS Caja, " +
                "Actores_pel AS Actores, STRING_AGG(Generos.Descripcion_G,', ') AS Generos " +
                "FROM Peliculas INNER JOIN Cajas ON Peliculas.Caja_pel = Cajas.Numero_C" +
                " INNER JOIN PeliculasxGeneros ON Peliculas.Id_pel = PeliculasxGeneros.Id_P_PxG INNER JOIN Generos ON PeliculasxGeneros.Id_G_PxG = Generos.Id_G " +
                "WHERE Actores_pel LIKE '%" + busqueda + "%' OR Nombre_pel LIKE '%" + busqueda + "%' " +
                "GROUP BY Id_pel, Nombre_pel, Caja_pel, Cajas.Descripcion_C, Actores_pel";*/
            
            consulta = "SELECT id_pel, nombre_pel, caja_pel, cajas.descripcion_caja, actores_pel FROM peliculas " +
               "INNER JOIN cajas ON peliculas.caja_pel = cajas.numero_caja " +
               "WHERE actores_pel LIKE '%" + busqueda + "%' OR nombre_pel LIKE '%" + busqueda + "%' " +
               "GROUP BY id_pel, nombre_pel, caja_pel, cajas.descripcion_caja, actores_pel";

            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            List<Pelicula> peliculas = new List<Pelicula>();
            while (reader.Read())
            {
                Pelicula pelicula = new Pelicula();
                pelicula.setId((int)reader["id_pel"]);
                pelicula.setNombre((string)reader["nombre_pel"]);
                Caja caja = new Caja();
                    caja.setId((int)reader["caja_pel"]);
                    caja.setDescripcion((string)reader["descripcion_caja"]);
                pelicula.setCaja(caja);
                pelicula.setActores((string)reader["actores_pel"]);
                DaoGenero daoGenero = new DaoGenero();
                    List<Genero> generos = daoGenero.ObtenerGenerosXPelicula(pelicula.getId());
                pelicula.setGenero(generos);
                peliculas.Add(pelicula);
            }
            reader.Close();
            return peliculas;
        }

        public int ObtenerUltimoId()
        {
            consulta = "SELECT MAX(Id_pel) FROM Peliculas";
            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            reader.Read();
            int id = (int) reader[0];
            return id;
        }
    }
}
