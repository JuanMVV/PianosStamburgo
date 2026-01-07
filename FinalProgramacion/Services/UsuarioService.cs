using AccesoDatos;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PianosStamburgo.Services
{
    public class UsuarioService
    {
        public IEnumerable<Usuario> ListarUsuarios()
        {
            using (var db = new ConexionDBDataContext())
            {
                var usuariosDb = db.Usuario.ToList();
                return usuariosDb;
            }
        }

        public void nuevoUsuario(Usuario usuario)
        {
            using (var db = new AccesoDatos.ConexionDBDataContext())
            {


                db.Usuario.InsertOnSubmit(new AccesoDatos.Usuario()
                {
                    nombreUsuario = usuario.nombreUsuario,
                    password = usuario.password,
                    nombre = usuario.nombre,
                    apellido = usuario.apellido,
                    calle = usuario.calle,
                    numero = usuario.numero,
                    id_barrio = usuario.id_barrio,
                    email = usuario.email,
                    telefono = usuario.telefono
                });
                db.SubmitChanges();
            }
        }
    }
}



            
    