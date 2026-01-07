using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DataAnnotationsExtensions;

namespace AccesoDatos.Model
{
    public class Usuario
    {

        public int id_usuario { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }

        public string calle { get; set; }
        [Integer(ErrorMessage = "error")]
        [Min(0, ErrorMessage = "Debe ser mayor a 0")]
        public int? numero { get; set; }
        public int id_barrio { get; set; }
        [Required(ErrorMessage = "Ingrese un mail")]
        [Email(ErrorMessage= "Ingrese un mail valido")]
        public string email { get; set; }
        [Integer]
        [Min (0, ErrorMessage="Debe ser mayor a 0")]
        public string telefono { get; set; }
        [Required(ErrorMessage = "Ingrese un usuario")]
        public string nombreUsuario { get; set; }
        [Required(ErrorMessage = "Ingrese una contraseña")]
        public string password { get; set; }
    }
}
