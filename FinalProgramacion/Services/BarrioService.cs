using AccesoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PianosStamburgo.Services
{
    public class BarrioService 
    {
        public IEnumerable<Barrio> ListarBarrios()
        {
            using (var db = new ConexionDBDataContext())
            {
                var lbdb = db.Barrio.ToList();
                var listaBarrios = lbdb.Select(x => new Barrio()
                {
                    id_barrio = x.id_barrio,
                    barrio1 = x.barrio1,
                });
                return listaBarrios;
            }
        }
    }
}
