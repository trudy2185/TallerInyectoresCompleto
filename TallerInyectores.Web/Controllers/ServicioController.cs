using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [SoloAdmin]
    public class ServicioController : Controller
    {
        private readonly ServicioBLL _bll;
        public ServicioController(ServicioBLL bll) => _bll = bll;

        public IActionResult Index() => View(_bll.Listar());
        public IActionResult Crear() => View(new Servicio { Activo = true });

        [HttpPost]
        public IActionResult Crear(Servicio s) { var (ok, msg) = _bll.Guardar(s); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(s); }

        public IActionResult Editar(int id) { var s = _bll.ObtenerPorId(id); if (s == null) return NotFound(); return View(s); }

        [HttpPost]
        public IActionResult Editar(Servicio s) { var (ok, msg) = _bll.Guardar(s); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(s); }

        [HttpPost]
        public IActionResult Eliminar(int id) { var (ok, msg) = _bll.Eliminar(id); TempData[ok ? "Exito" : "Error"] = msg; return RedirectToAction("Index"); }
    }
}
