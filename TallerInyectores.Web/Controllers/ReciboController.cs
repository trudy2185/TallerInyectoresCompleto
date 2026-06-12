using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.Web.Controllers
{
    [UsuarioLogueado]
    public class ReciboController : Controller
    {
        private readonly ReciboBLL _bll;
        private readonly OrdenBLL  _ordenBLL;

        public ReciboController(ReciboBLL bll, OrdenBLL ordenBLL)
        { _bll = bll; _ordenBLL = ordenBLL; }

        public IActionResult Index() => View(_bll.Listar());

        public IActionResult Detalle(int id)
        {
            var r = _bll.ObtenerPorId(id);
            if (r == null) return NotFound();
            return View(r);
        }

        public IActionResult RegistrarPago(int idOrden)
        {
            var orden = _ordenBLL.ObtenerPorId(idOrden);
            ViewBag.IdOrden = idOrden;
            ViewBag.Total   = (orden?.Total ?? 0).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
            return View();
        }

        [HttpPost]
        public IActionResult RegistrarPago(int idOrden, decimal monto, string metodoPago, string numOperacion)
        {
            var (ok, msg, idRecibo) = _bll.Registrar(idOrden, monto, metodoPago, numOperacion);
            TempData[ok ? "Exito" : "Error"] = msg;
            return ok ? RedirectToAction("Detalle", new { id = idRecibo })
                      : RedirectToAction("Detalle", "Orden", new { id = idOrden });
        }

        public IActionResult DescargarPdf(int id)
        {
            var r = _bll.ObtenerPorId(id);
            if (r == null) return NotFound();
            var pdf = PdfGenerator.GenerarRecibo(r);
            return File(pdf, "application/pdf", $"Recibo_{r.NumeroRecibo}.pdf");
        }
    }
}
