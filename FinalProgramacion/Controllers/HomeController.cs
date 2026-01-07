using AccesoDatos.Model;
using AccesoDatos.Models;
using FinalProgramacion.Services;
using PianosStamburgo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PianosStamburgo.Controllers
{
    public class HomeController : Controller
    {
        private ProductoService productoService = new ProductoService();
        private UsuarioService usuarioService = new UsuarioService();
        private BarrioService barrioService = new BarrioService();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Venta()
        {                        
            var listaProductos = productoService.ListarProductos();
            return View(listaProductos);
        }

        public ActionResult Producto(int id_producto)
        {           
            var producto = productoService.ObtenerProducto(id_producto);

            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        public ActionResult Comprar(int id_producto)
        {
            if (Session["login"] == null)
            {
                return RedirectToAction("Ingresar");
            }
            else
            {
                var carrito = Session["carrito"] as List<AccesoDatos.Producto>;
                if (carrito == null)
                    carrito = new List<AccesoDatos.Producto>();
                var productoSeleccionado = productoService.ObtenerProducto(id_producto);
                carrito.Add(productoSeleccionado);
                Session["carrito"] = carrito;
                return RedirectToAction("Carrito");
            }
        }

        public ActionResult Usuario()
        {
            if (Session["login"] == null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Perfil");
            }
        }

        public ActionResult Ingresar()
        {
            if (TempData["Ingresar"] == "Registro")
                ViewData["Ingresar"] = "Registro";
            return View();
        }

        [HttpPost]
        public ActionResult Ingresar(LoginUsuario login)
        {
            if (ModelState.IsValid)
            {
                var listaUsuarios = usuarioService.ListarUsuarios(); 
                foreach (var usudb in listaUsuarios)
                {
                    if (login.password == usudb.password && login.nombreUsuario == usudb.nombreUsuario)
                    {
                        Session["login"] = login;
                        break;
                    }
                }

                if (Session["login"] == null)
                {

                    ViewData["Ingresar"] = "Error";
                    return View(login);
                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            else
            {
                return View();
            }

        }

        public ActionResult Registrar()
        {            
            var listaBarrios = barrioService.ListarBarrios();
            ViewBag.listaBarrios = listaBarrios;
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(AccesoDatos.Usuario usuario)
        {         
            ViewBag.listaBarrios = barrioService.ListarBarrios();
            if (ModelState.IsValid)
            {
                usuarioService.nuevoUsuario(usuario);
                TempData["Ingresar"] = "Registro";
                return RedirectToAction("Ingresar");
            }
            else
            {
                return View();
            }
        }

        public ActionResult Carrito()
        {
            var carrito = Session["carrito"] as List<AccesoDatos.Producto>;
            if (TempData["Compra"] == "Si")
                ViewData["Compra"] = "Si";
            return View(carrito);
        }

        public ActionResult Remover(int id_producto)
        {
            var carrito = Session["carrito"] as List<AccesoDatos.Producto>;
            foreach (var producto in carrito)
            {
                if (producto.id_producto == id_producto)
                {
                    carrito.Remove(producto);
                    break;
                }
            }

            Session["carrito"] = carrito;
            return RedirectToAction("Carrito");
        }


        public ActionResult Contacto()
        {
            return View();
        }

        public ActionResult Perfil()
        {
            var db = new AccesoDatos.ConexionDBDataContext();
            var lbdb = db.Barrio.ToList();
            var listaBarrioModel = lbdb.Select(x => new AccesoDatos.Model.Barrio()
            {
                id_barrio = x.id_barrio,
                barrio = x.barrio1,
            });
            IEnumerable<AccesoDatos.Model.Barrio> listaBarrios = listaBarrioModel.ToList();
            ViewBag.listaBarrios = listaBarrios;

            //cargar usuario logueado

            var loged = Session["login"] as AccesoDatos.Models.LoginUsuario;
            var listaUsuarios = db.Usuario.ToList();
            var listaUsuarioModel = listaUsuarios.Select(x => new AccesoDatos.Model.Usuario()
            {
                id_usuario = x.id_usuario,
                nombre = x.nombre,
                apellido = x.apellido,
                nombreUsuario = x.nombreUsuario,
                password = x.password,
                calle = x.calle,
                numero = (int)x.numero,
                id_barrio = (int)x.id_barrio,
                telefono = x.telefono,
                email = x.email
            });
            var usuario = new AccesoDatos.Model.Usuario();
            foreach (var u in listaUsuarioModel)
            {
                if (loged.nombreUsuario == u.nombreUsuario)
                {
                    usuario = u;
                    break;
                }
            }
            return View(usuario);
        }

        [HttpPost]
        public ActionResult Perfil(AccesoDatos.Model.Usuario usuario)
        {
            var db = new AccesoDatos.ConexionDBDataContext();
            var lbdb = db.Barrio.ToList();
            var listaBarrioModel = lbdb.Select(x => new AccesoDatos.Model.Barrio()
            {
                id_barrio = x.id_barrio,
                barrio = x.barrio1,
            });
            IEnumerable<AccesoDatos.Model.Barrio> listaBarrios = listaBarrioModel.ToList();
            ViewBag.listaBarrios = listaBarrios;

            var update = (from a in db.Usuario
                          where a.id_usuario == usuario.id_usuario
                          select a).Single();

            update.nombre = usuario.nombre;
            update.apellido = usuario.apellido;
            if (usuario.password != null) update.password = usuario.password;
            update.id_barrio = usuario.id_barrio;
            update.calle = usuario.calle;
            update.numero = usuario.numero;
            update.email = usuario.email;
            update.telefono = usuario.telefono;
            db.SubmitChanges();
            return View();
        }

        public ActionResult Logout()
        {
            Session["login"] = null;
            return RedirectToAction("Index");
        }

        public ActionResult CompraFinal()
        {
            var db = new AccesoDatos.ConexionDBDataContext();
            var loged = Session["login"] as AccesoDatos.Models.LoginUsuario;
            var listaUsuarios = db.Usuario.ToList();
            var usuario = new AccesoDatos.Usuario();
            foreach (var u in listaUsuarios)
            {
                if (loged.nombreUsuario == u.nombreUsuario)
                {
                    usuario = u;
                    break;
                }
            }
            var carrito = Session["Carrito"] as List<AccesoDatos.Producto>;
            db.Pedido.InsertOnSubmit(new AccesoDatos.Pedido()
            {
                id_usuario = usuario.id_usuario,
                fecha = DateTime.Today
            });
            db.SubmitChanges();
            var pedidos = db.Pedido.ToList();
            foreach(var producto in carrito){
                db.Detalle_pedido.InsertOnSubmit(new AccesoDatos.Detalle_pedido()
                {
                    id_pedido= pedidos.Last().id_pedido,
                    id_producto=producto.id_producto
                });
                db.SubmitChanges();
            }

            TempData["Compra"] = "Si";

            return RedirectToAction("Carrito");
        }
    }


}
