using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace AccesoDatos.Models
{
    public class LoginUsuario
    
    {        
        [Required(ErrorMessage="El usuario es requerido")]
        public string nombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraaseña es requerida")]     
        public string password { get; set; }
    }
}
