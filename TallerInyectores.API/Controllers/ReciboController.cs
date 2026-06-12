using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// Registro de pagos y consulta de recibos.
    /// Accesible para Admin y Usuario.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReciboController : ControllerBase
    {
        private readonly ReciboBLL _bll;
        public ReciboController(ReciboBLL bll) => _bll = bll;

        // GET /api/recibo
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/recibo/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var recibo = _bll.ObtenerPorId(id);
            if (recibo == null) return NotFound(new { mensaje = "Recibo no encontrado." });
            return Ok(recibo);
        }

        // GET /api/recibo/orden/{idOrden}
        [HttpGet("orden/{idOrden:int}")]
        public IActionResult ObtenerPorOrden(int idOrden)
        {
            var recibo = _bll.ObtenerPorOrden(idOrden);
            if (recibo == null) return NotFound(new { mensaje = "Esta orden no tiene recibo aún." });
            return Ok(recibo);
        }

        // GET /api/recibo/mes/{mes}/{anio} — solo Admin
        [Authorize(Roles = "Administrador")]
        [HttpGet("mes/{mes:int}/{anio:int}")]
        public IActionResult ListarPorMes(int mes, int anio) => Ok(_bll.ListarPorMes(mes, anio));

        // POST /api/recibo
        [HttpPost]
        public IActionResult Registrar([FromBody] PeticionPago req)
        {
            var (ok, msg, idRecibo) = _bll.Registrar(
                req.IdOrden, req.Monto, req.MetodoPago, req.NumOperacion);

            if (!ok) return BadRequest(new { mensaje = msg });

            var recibo = _bll.ObtenerPorId(idRecibo);
            return Ok(new { mensaje = msg, recibo });
        }

        public record PeticionPago(int IdOrden, decimal Monto, string MetodoPago, string NumOperacion);
    }
}
