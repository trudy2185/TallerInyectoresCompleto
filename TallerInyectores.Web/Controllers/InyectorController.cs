using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [UsuarioLogueado]
    public class InyectorController : Controller
    {
        private readonly InyectorBLL _bll;
        public InyectorController(InyectorBLL bll) => _bll = bll;

        public IActionResult Index() => View(_bll.Listar());
        public IActionResult Crear() => View(new Inyector { Activo = true });

        [HttpPost]
        public IActionResult Crear(Inyector i) { var (ok, msg) = _bll.Guardar(i); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(i); }

        [SoloAdmin]
        public IActionResult Editar(int id) { var i = _bll.ObtenerPorId(id); if (i == null) return NotFound(); return View(i); }

        [HttpPost][SoloAdmin]
        public IActionResult Editar(Inyector i) { var (ok, msg) = _bll.Guardar(i); TempData[ok ? "Exito" : "Error"] = msg; return ok ? RedirectToAction("Index") : View(i); }

        [HttpPost][SoloAdmin]
        public IActionResult Eliminar(int id) { var (ok, msg) = _bll.Eliminar(id); TempData[ok ? "Exito" : "Error"] = msg; return RedirectToAction("Index"); }
    }
}
