using Microsoft.AspNetCore.Mvc;
using FarmaciaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaWeb.Controllers
{
    public class MedicamentoController : Controller
    {
        private readonly FarmaciaContext _context;

        public MedicamentoController(FarmaciaContext context)
        {
            _context = context;
        }

        private bool HaySesion()
        {
            return HttpContext.Session.GetString("Nombre") != null;
        }

        // VER LISTA
        public IActionResult Index()
        {
            if (!HaySesion()) return RedirectToAction("Login", "Cliente");
            var lista = _context.Medicamentos.ToList();
            return View(lista);
        }

        // COMPRAR
        public IActionResult Comprar()
        {
            if (!HaySesion()) return RedirectToAction("Login", "Cliente");
            var lista = _context.Medicamentos.ToList();
            return View(lista);
        }

        [HttpPost]
        public IActionResult Comprar(int medicamentoId, int cantidad)
        {
            if (!HaySesion()) return RedirectToAction("Login", "Cliente");

            Medicamento m = _context.Medicamentos.FirstOrDefault(x => x.Id == medicamentoId);
            int tipoCliente = HttpContext.Session.GetInt32("TipoCliente") ?? 2;

            double total = m.Precio * cantidad;
            double descuento = 0;

            if (tipoCliente == 1)
            {
                descuento = total * 0.15;
                total = total - descuento;
            }

            double totalAcumulado = double.Parse(HttpContext.Session.GetString("TotalAcumulado") ?? "0");
            double totalDescuentos = double.Parse(HttpContext.Session.GetString("TotalDescuentos") ?? "0");
            int cantidadProductos = HttpContext.Session.GetInt32("CantidadProductos") ?? 0;

            HttpContext.Session.SetString("TotalAcumulado", (totalAcumulado + total).ToString());
            HttpContext.Session.SetString("TotalDescuentos", (totalDescuentos + descuento).ToString());
            HttpContext.Session.SetInt32("CantidadProductos", cantidadProductos + cantidad);

            ViewBag.Mensaje = "Compra exitosa: " + m.Nombre + " x" + cantidad;
            ViewBag.Total = total;
            ViewBag.Descuento = descuento;

            return View("CompraExitosa");
        }

        // RESUMEN
        public IActionResult Resumen()
        {
            if (!HaySesion()) return RedirectToAction("Login", "Cliente");

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.TipoCliente = HttpContext.Session.GetInt32("TipoCliente") == 1 ? "Adulto Mayor" : "Publico General";
            ViewBag.TotalAcumulado = double.Parse(HttpContext.Session.GetString("TotalAcumulado") ?? "0");
            ViewBag.TotalDescuentos = double.Parse(HttpContext.Session.GetString("TotalDescuentos") ?? "0");
            ViewBag.CantidadProductos = HttpContext.Session.GetInt32("CantidadProductos") ?? 0;

            return View();
        }

        // CRUD
        public IActionResult Crear() { return View(); }

        [HttpPost]
        public IActionResult Crear(Medicamento m)
        {
            _context.Medicamentos.Add(m);
            _context.SaveChanges();
            TempData["Mensaje"] = "Medicamento agregado con éxito";
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            Medicamento m = _context.Medicamentos.FirstOrDefault(x => x.Id == id);
            return View(m);
        }

        [HttpPost]
        public IActionResult Editar(Medicamento m)
        {
            _context.Medicamentos.Update(m);
            _context.SaveChanges();
            TempData["Mensaje"] = "Medicamento editado con éxito";
            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            Medicamento m = _context.Medicamentos.FirstOrDefault(x => x.Id == id);
            _context.Medicamentos.Remove(m);
            _context.SaveChanges();
            TempData["Mensaje"] = "Medicamento eliminado con éxito";
            return RedirectToAction("Index");
        }
    }
}