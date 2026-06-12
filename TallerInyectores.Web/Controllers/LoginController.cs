using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioBLL _bll;
        public LoginController(UsuarioBLL bll) => _bll = bll;

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") != null)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost]
        public IActionResult Index(string nombreUsuario, string clave)
        {
            var usuario = _bll.Login(nombreUsuario, clave);
            if (usuario == null) { TempData["Error"] = "Usuario o clave incorrectos."; return View(); }
            if (!usuario.Activo) { TempData["Error"] = "Usuario inactivo."; return View(); }
            HttpContext.Session.SetInt32("IdUsuario",  usuario.IdUsuario);
            HttpContext.Session.SetString("Nombre",    usuario.Nombre);
            HttpContext.Session.SetInt32("IdRol",      usuario.IdRol);
            HttpContext.Session.SetString("NombreRol", usuario.NombreRol);
            if (usuario.EsAdmin)
                return RedirectToAction("Index", "Dashboard");
            else
                return RedirectToAction("Index", "Orden");
        }

        public IActionResult Salir() { HttpContext.Session.Clear(); return RedirectToAction("Index"); }
        public IActionResult Denegado() => View();
    }
}
