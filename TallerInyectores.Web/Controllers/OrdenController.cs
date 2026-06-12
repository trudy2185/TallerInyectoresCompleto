using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.Web.Controllers
{
    [UsuarioLogueado]
    public class OrdenController : Controller
    {
        private readonly OrdenBLL _bll;
        private readonly ClienteBLL _clienteBLL;
        private readonly MecanicoBLL _mecanicoBLL;
        private readonly InyectorBLL _inyectorBLL;
        private readonly ServicioBLL _servicioBLL;

        public OrdenController(OrdenBLL bll, ClienteBLL clienteBLL, MecanicoBLL mecanicoBLL,
            InyectorBLL inyectorBLL, ServicioBLL servicioBLL)
        { _bll=bll; _clienteBLL=clienteBLL; _mecanicoBLL=mecanicoBLL; _inyectorBLL=inyectorBLL; _servicioBLL=servicioBLL; }

        public IActionResult Index(string? estado = null)
        {
            var lista = string.IsNullOrEmpty(estado) ? _bll.Listar() : _bll.ListarPorEstado(estado);
            ViewBag.EstadoFiltro = estado;
            return View(lista);
        }

        public IActionResult Crear()
        {
            CargarCombos();
            var idMecanico = _bll.ObtenerIdMecanicoPrincipal();
            return View(new Orden { FechaIngreso = DateTime.Now, IdMecanico = idMecanico });
        }

        [HttpPost]
        public IActionResult Crear(Orden o)
        {
            var (ok, msg) = _bll.Crear(o);
            TempData[ok ? "Exito" : "Error"] = msg;
            if (!ok) { CargarCombos(); return View(o); }
            int id = int.Parse(msg.Split('#')[1].Split(' ')[0]);
            return RedirectToAction("Detalle", new { id });
        }

        public IActionResult Detalle(int id)
        {
            var o = _bll.ObtenerPorId(id);
            if (o == null) return NotFound();
            o.Inyectores = _bll.ListarInyectoresPorOrden(id);
            o.Servicios  = _bll.ListarServiciosPorOrden(id);

            var servicios = _servicioBLL.ListarActivos();
            ViewBag.Inyectores    = new SelectList(_inyectorBLL.ListarActivos(), "IdInyector", "Modelo");
            ViewBag.Servicios     = new SelectList(servicios, "IdServicio", "Nombre");
            ViewBag.ServiciosJson = System.Text.Json.JsonSerializer.Serialize(
                servicios.Select(s => new { s.IdServicio, s.PrecioBase })
            );
            return View(o);
        }

        [HttpPost]
        public IActionResult AgregarInyector(int idOrden, int idInyector, int cantidad)
        {
            var (ok, msg) = _bll.AgregarInyector(new DetalleInyector { IdOrden=idOrden, IdInyector=idInyector, Cantidad=cantidad });
            TempData[ok ? "Exito" : "Error"] = msg;
            return RedirectToAction("Detalle", new { id = idOrden });
        }

        [HttpPost]
        public IActionResult AgregarServicio(int idOrden, int idServicio, int cantidad, decimal precio)
        {
            var (ok, msg) = _bll.AgregarServicio(new DetalleServicio { IdOrden=idOrden, IdServicio=idServicio, Cantidad=cantidad, PrecioUnitario=precio });
            TempData[ok ? "Exito" : "Error"] = msg;
            return RedirectToAction("Detalle", new { id = idOrden });
        }

        [HttpPost]
        public IActionResult EliminarInyector(int idDetalle, int idOrden)
        { _bll.EliminarInyector(idDetalle); return RedirectToAction("Detalle", new { id = idOrden }); }

        [HttpPost]
        public IActionResult EliminarServicio(int idDetalle, int idOrden)
        { _bll.EliminarServicio(idDetalle); return RedirectToAction("Detalle", new { id = idOrden }); }

        [HttpPost]
        public IActionResult CambiarEstado(int idOrden, string estado)
        {
            var (ok, msg) = _bll.CambiarEstado(idOrden, estado);
            TempData[ok ? "Exito" : "Error"] = msg;
            return RedirectToAction("Detalle", new { id = idOrden });
        }

        private void CargarCombos()
        {
            ViewBag.Clientes  = new SelectList(_clienteBLL.Listar(), "IdCliente", "NombreCompleto");
            ViewBag.Mecanicos = new SelectList(_mecanicoBLL.ListarActivos(), "IdMecanico", "NombreCompleto");
        }
    }
}
