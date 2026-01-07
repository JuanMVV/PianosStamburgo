using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Model
{
    public class Producto
    {
        public int id_producto { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
    }
}
