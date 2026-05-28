using Microsoft.AspNetCore.Mvc;
using FarmaciaWeb.Models;

namespace FarmaciaWeb.Controllers
{
    public class ClienteController : Controller
    {
        // MOSTRAR FORMULARIO LOGIN
        public IActionResult Login()
        {
            return View();
        }

        // GUARDAR LOGIN EN SESSION
        [HttpPost]
        public IActionResult Login(string nombre, int tipoCliente, string clave)
        {
            HttpContext.Session.SetString("Nombre", nombre);
            HttpContext.Session.SetInt32("TipoCliente", tipoCliente);
            HttpContext.Session.SetString("TotalAcumulado", "0");
            HttpContext.Session.SetString("TotalDescuentos", "0");
            HttpContext.Session.SetInt32("CantidadProductos", 0);

            if (clave == "admin123")
                HttpContext.Session.SetString("Rol", "admin");
            else
                HttpContext.Session.SetString("Rol", "usuario");

            return RedirectToAction("Index", "Medicamento");
        }

        // CERRAR SESION
        public IActionResult Salir()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
