using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dao;
using Entidad;

namespace Negocio
{
    public class NegocioCaja
    {
        DaoCaja cajaDao = new DaoCaja();
        Caja caja = new Caja();

        public NegocioCaja() { }

        public List<Caja> ObtenerTodas()
        {
            return cajaDao.ObtenerTodas();
        }
    }
}
