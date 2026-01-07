using AccesoDatos;
using System.Collections.Generic;
using System.Linq;

namespace FinalProgramacion.Services
{
    public class ProductoService 
    {
            public Producto ObtenerProducto(int idProducto)
            {
                using (var db = new ConexionDBDataContext())
                {
                    var productoDb = db.Producto
                        .FirstOrDefault(p => p.id_producto == idProducto);

                    if (productoDb == null)
                        return null;

                    return new Producto
                    {
                        id_producto = productoDb.id_producto,
                        titulo = productoDb.titulo,
                        descripcion = productoDb.descripcion,
                        precio = productoDb.precio 
                    };
                }
            }

            public IEnumerable<Producto> ListarProductos()
        {
            using (var db = new ConexionDBDataContext())
            {              
                var productosDb = db.Producto.ToList();
                var listaProductosModel = productosDb.Select(x => new Producto()
                {
                    id_producto = x.id_producto,
                    titulo = x.titulo,
                    descripcion = x.descripcion,
                    precio = x.precio
                });

                return listaProductosModel;                
            }
        }

            
           
            

    }    
}
