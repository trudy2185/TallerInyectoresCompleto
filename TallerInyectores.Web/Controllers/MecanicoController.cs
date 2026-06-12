using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [SoloAdmin]
    public class MecanicoController : Controller
    {
        private readonly MecanicoBLL _bll;
        public MecanicoController(MecanicoBLL bll) => _bll = bll;

        public IActionResult Index() => View(_bll.Listar());
        public IActionResult Crear() => View(new Mecanico { Activo = true });

        [HttpPost]
        public IActionResult Crear(Mecanico m) { var (ok, msg) = _bll.Guardar(m); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(m); }

        public IActionResult Editar(int id) { var m = _bll.ObtenerPorId(id); if (m == null) return NotFound(); return View(m); }

        [HttpPost]
        public IActionResult Editar(Mecanico m) { var (ok, msg) = _bll.Guardar(m); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(m); }

        [HttpPost]
        public IActionResult Eliminar(int id) { var (ok, msg) = _bll.Eliminar(id); TempData[ok ? "Exito" : "Error"] = msg; return RedirectToAction("Index"); }
    }
}
