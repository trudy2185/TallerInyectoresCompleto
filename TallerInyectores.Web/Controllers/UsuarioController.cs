using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [SoloAdmin]
    public class UsuarioController : Controller
    {
        private readonly UsuarioBLL _bll;
        public UsuarioController(UsuarioBLL bll) => _bll = bll;

        public IActionResult Index() => View(_bll.Listar());
        public IActionResult Crear() { ViewBag.Roles = new SelectList(_bll.ListarRoles(), "IdRol", "Nombre"); return View(new Usuario { Activo = true }); }

        [HttpPost]
        public IActionResult Crear(Usuario u)
        {
            var (ok, msg) = _bll.Guardar(u);
            TempData[ok ? "Exito" : "Error"] = msg;
            if (!ok) { ViewBag.Roles = new SelectList(_bll.ListarRoles(), "IdRol", "Nombre"); return View(u); }
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var u = _bll.ObtenerPorId(id);
            if (u == null) return NotFound();
            ViewBag.Roles = new SelectList(_bll.ListarRoles(), "IdRol", "Nombre");
            return View(u);
        }

        [HttpPost]
        public IActionResult Editar(Usuario u)
        {
            var (ok, msg) = _bll.Guardar(u);
            TempData[ok ? "Exito" : "Error"] = msg;
            if (!ok) { ViewBag.Roles = new SelectList(_bll.ListarRoles(), "IdRol", "Nombre"); return View(u); }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id) { var (ok, msg) = _bll.Eliminar(id); TempData[ok ? "Exito" : "Error"] = msg; return RedirectToAction("Index"); }

        public IActionResult CambiarClave(int id) { var u = _bll.ObtenerPorId(id); if (u == null) return NotFound(); return View(u); }

        [HttpPost]
        public IActionResult CambiarClave(int idUsuario, string nuevaClave, string confirmar)
        {
            if (nuevaClave != confirmar) { TempData["Error"] = "Las claves no coinciden."; return RedirectToAction("CambiarClave", new { id = idUsuario }); }
            var (ok, msg) = _bll.CambiarClave(idUsuario, nuevaClave);
            TempData[ok ? "Exito" : "Error"] = msg;
            return RedirectToAction("Index");
        }
    }
}
