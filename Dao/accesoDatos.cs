using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Dao
{
    public class accesoDatos
    {
        private string ruta;
        private SqlConnection conexion;
        private SqlCommand comando;

        public accesoDatos()
        {
            ruta =
            "Data Source=LAPTOP-27CBNA5V\\SQLEXPRESS;Initial Catalog=bd_peliculas;Integrated Security=True";
            conexion = new SqlConnection(ruta);
        }

        public SqlDataReader ejecutarConDevolucion(string query, List<SqlParameter> parametros = null)
        {
            if (conexion.State == System.Data.ConnectionState.Closed) //CHEQUEa QUE LA CONEXION ESTE ABIERTA SI NO ES ASI, SE ABRE
            {
                conexion.Open();
            }

            comando = new SqlCommand(query, conexion);
            if (parametros != null)
            {
                comando.Parameters.AddRange(parametros.ToArray());
            }

            SqlDataReader reader = comando.ExecuteReader();
            return reader;
        }

        public bool ejecutarSinDevolucion(string query, SqlParameter parametro = null)
        {
            try
            {
                if (conexion.State == System.Data.ConnectionState.Closed) //CHEQUEa QUE LA CONEXION ESTE ABIERTA SI NO ES ASI, SE ABRE
                {
                    conexion.Open();
                }

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    if (parametro != null)
                    {
                        comando.Parameters.Add(parametro);
                    }

                    comando.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return false;
            }
            finally
            {
                if (conexion.State == System.Data.ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }

        public bool ejecutarSinDevolucion(string query, List<SqlParameter> parametros = null)
        {
            try
            {
                if (conexion.State == System.Data.ConnectionState.Closed) //CHEQUEa QUE LA CONEXION ESTE ABIERTA SI NO ES ASI, SE ABRE
                {
                    conexion.Open();
                }

                comando = new SqlCommand(query, conexion);
                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros.ToArray());
                }

                if (comando.ExecuteNonQuery() >= 1)
                {
                    conexion.Close();
                    return true;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return false;
            }

            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
            Console.WriteLine("LLEGO HASTA ACA");
            return false;
        }

        private SqlDataAdapter ObtenerAdaptador(String consultaSql, SqlConnection cn)
        {
            SqlDataAdapter adaptador;
            try
            {
                adaptador = new SqlDataAdapter(consultaSql, cn);
                return adaptador;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                return null;
            }
        }

        public DataTable ObtenerTabla(String NombreTabla, String Sql)
        {
            DataSet ds = new DataSet();
            if (conexion.State == System.Data.ConnectionState.Closed)
            {
                conexion.Open();
            }
            try
            {
                SqlDataAdapter adp = ObtenerAdaptador(Sql, conexion);
                adp.Fill(ds, NombreTabla);
                conexion.Close();
                return ds.Tables[NombreTabla];
            }
            catch
            {
                conexion.Close();
                return null;
            }
        }

        /*public DataTable EjecutarSP_SinParametros(String NombreSP)
        {
            DataTable tabla = new DataTable();
            conexion.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexion;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = NombreSP;
            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            adaptador.Fill(tabla);
            conexion.Close();

            return tabla;
        }*/

        /*public DataTable EjecutarProcedimientoAlmacenado(SqlCommand Comando, string NombreSP)
        {
            DataTable tabla = new DataTable();

            try
            {
                // Configurar el comando
                Comando.Connection = conexion;
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.CommandText = NombreSP;

                // Usar SqlDataAdapter para llenar la tabla
                using (SqlDataAdapter adaptador = new SqlDataAdapter(Comando))
                {
                    conexion.Open();
                    adaptador.Fill(tabla);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }

            return tabla;
        }*/

        public DataTable EjecutarProcedimientoAlmacenado(SqlCommand Comando, String NombreSP)
        {
            DataTable tabla = new DataTable();
            Comando.Connection = conexion;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = NombreSP;
            if (conexion.State == System.Data.ConnectionState.Closed) //CHEQUEa QUE LA CONEXION ESTE ABIERTA SI NO ES ASI, SE ABRE
            {
                conexion.Open();
            }
            SqlDataAdapter adaptador = new SqlDataAdapter(Comando);
            adaptador.Fill(tabla);
            conexion.Close();
            return tabla;
        }

        /*public int ejecutaTransaccion(String consulta) //Insertar, eliminar o modificar
        {
            SqlConnection conexion = new SqlConnection(ruta);
            conexion.Open();
            //El sqlCommand me sirve para realizar instrucciones de tipo insert, delete y update
            SqlCommand comando = new SqlCommand(consulta, conexion);

            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas;
        }*/

        public Boolean existe(String consulta)
        {
            Boolean estado = false;
            conexion.Open();
            SqlCommand cmd = new SqlCommand(consulta, conexion);
            SqlDataReader datos = cmd.ExecuteReader();
            if (datos.Read())
            {
                estado = true;
            }
            return estado;
        }
    }
}
