using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [UsuarioLogueado]
    public class ClienteController : Controller
    {
        private readonly ClienteBLL _bll;
        private readonly IWebHostEnvironment _env;

        public ClienteController(ClienteBLL bll, IWebHostEnvironment env)
        {
            _bll = bll;
            _env = env;
        }

        public IActionResult Index() => View(_bll.Listar());

        public IActionResult Crear() => View(new Cliente());

        [HttpPost]
        public async Task<IActionResult> Crear(Cliente c, IFormFile? fotoFile)
        {
            c.FotoUrl = await GuardarFoto(fotoFile, null);
            var (ok, msg) = _bll.Guardar(c);
            TempData[ok ? "Exito" : "Error"] = msg;
            return ok ? RedirectToAction("Index") : View(c);
        }

        [SoloAdmin]
        public IActionResult Editar(int id)
        {
            var c = _bll.ObtenerPorId(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost]
        [SoloAdmin]
        public async Task<IActionResult> Editar(Cliente c, IFormFile? fotoFile)
        {
            // Si sube foto nueva la reemplaza; si no, conserva la anterior
            var fotoAnterior = _bll.ObtenerPorId(c.IdCliente)?.FotoUrl;
            c.FotoUrl = await GuardarFoto(fotoFile, fotoAnterior);
            var (ok, msg) = _bll.Guardar(c);
            TempData[ok ? "Exito" : "Error"] = msg;
            return ok ? RedirectToAction("Index") : View(c);
        }

        [HttpPost]
        [SoloAdmin]
        public IActionResult Eliminar(int id)
        {
            // Eliminar foto del disco si existe
            var cliente = _bll.ObtenerPorId(id);
            if (cliente?.FotoUrl != null)
                EliminarFotoArchivo(cliente.FotoUrl);

            var (ok, msg) = _bll.Eliminar(id);
            TempData[ok ? "Exito" : "Error"] = msg;
            return RedirectToAction("Index");
        }

        // ── Helpers de foto ──────────────────────────────────
        private async Task<string?> GuardarFoto(IFormFile? file, string? fotoActual)
        {
            if (file == null || file.Length == 0)
                return fotoActual;   // sin cambios

            // Validar extensión
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
                return fotoActual;

            // Crear carpeta si no existe
            var carpeta = Path.Combine(_env.WebRootPath, "fotos", "clientes");
            Directory.CreateDirectory(carpeta);

            // Eliminar foto anterior si existe
            if (fotoActual != null) EliminarFotoArchivo(fotoActual);

            // Guardar nueva foto con nombre único
            var nombreArchivo = $"{Guid.NewGuid()}{ext}";
            var rutaFisica    = Path.Combine(carpeta, nombreArchivo);

            using var stream = new FileStream(rutaFisica, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/fotos/clientes/{nombreArchivo}";
        }

        private void EliminarFotoArchivo(string fotoUrl)
        {
            try
            {
                var rutaFisica = Path.Combine(_env.WebRootPath, fotoUrl.TrimStart('/'));
                if (System.IO.File.Exists(rutaFisica))
                    System.IO.File.Delete(rutaFisica);
            }
            catch { /* ignorar errores de archivo */ }
        }
    }
}
