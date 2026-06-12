using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// Reporte mensual solo para Administrador.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteController : ControllerBase
    {
        private readonly ReciboBLL _reciboBll;
        private readonly OrdenBLL  _ordenBll;

        public ReporteController(ReciboBLL reciboBll, OrdenBLL ordenBll)
        { _reciboBll = reciboBll; _ordenBll = ordenBll; }

        // GET /api/reporte/mensual/{mes}/{anio}
        [HttpGet("mensual/{mes:int}/{anio:int}")]
        public IActionResult ReporteMensual(int mes, int anio)
        {
            var recibos = _reciboBll.ListarPorMes(mes, anio);

            var totalRecaudado  = recibos.Sum(r => r.Monto);
            var totalOrdenes    = recibos.Count;
            var porMetodoPago   = recibos
                .GroupBy(r => r.MetodoPago)
                .Select(g => new { MetodoPago = g.Key, Total = g.Sum(r => r.Monto), Cantidad = g.Count() });

            return Ok(new
            {
                mes,
                anio,
                totalRecaudado,
                totalOrdenes,
                porMetodoPago,
                recibos
            });
        }
    }
}
