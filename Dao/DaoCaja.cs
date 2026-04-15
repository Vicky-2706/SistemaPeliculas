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
    public class DaoCaja
    {
        private accesoDatos acceso = new accesoDatos();
        private string consulta;

        public DaoCaja() { }

        public List<Caja> ObtenerTodas()
        {
            consulta = "SELECT numero_caja, descripcion_caja FROM cajas";

            SqlDataReader reader = acceso.ejecutarConDevolucion(consulta);
            List<Caja> cajas = new List<Caja>();

            while (reader.Read())
            {
                Caja caja = new Caja();
                caja.setId((int)reader["numero_caja"]);
                caja.setDescripcion((string)reader["descripcion_caja"]);
                cajas.Add(caja);
            }
            reader.Close();
            return cajas;
        }

        public void Alta() { }

        public void Baja() { }
    }
}
