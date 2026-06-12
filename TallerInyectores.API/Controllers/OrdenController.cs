using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// Órdenes de trabajo. Accesible para Admin y Usuario.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdenController : ControllerBase
    {
        private readonly OrdenBLL _bll;
        public OrdenController(OrdenBLL bll) => _bll = bll;

        // GET /api/orden
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/orden/estado/{estado}
        [HttpGet("estado/{estado}")]
        public IActionResult ListarPorEstado(string estado) => Ok(_bll.ListarPorEstado(estado));

        // GET /api/orden/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var orden = _bll.ObtenerPorId(id);
            if (orden == null) return NotFound(new { mensaje = "Orden no encontrada." });
            orden.Inyectores = _bll.ListarInyectoresPorOrden(id);
            orden.Servicios = _bll.ListarServiciosPorOrden(id);
            return Ok(orden);
        }

        // GET /api/orden/{id}/inyectores
        [HttpGet("{id:int}/inyectores")]
        public IActionResult ListarInyectores(int id) => Ok(_bll.ListarInyectoresPorOrden(id));

        // GET /api/orden/{id}/servicios
        [HttpGet("{id:int}/servicios")]
        public IActionResult ListarServicios(int id) => Ok(_bll.ListarServiciosPorOrden(id));

        // POST /api/orden
        [HttpPost]
        public IActionResult Crear([FromBody] Orden o)
        {
            o.IdOrden = 0;
            var (ok, msg) = _bll.Crear(o);
            if (!ok) return BadRequest(new { mensaje = msg });

            int idNuevo = int.Parse(msg.Split('#')[1].Split(' ')[0]);
            var ordenCreada = _bll.ObtenerPorId(idNuevo);
            ordenCreada.Inyectores = _bll.ListarInyectoresPorOrden(idNuevo);
            ordenCreada.Servicios = _bll.ListarServiciosPorOrden(idNuevo);
            return Ok(new { mensaje = msg, orden = ordenCreada });
        }

        // PATCH /api/orden/{id}/estado
        [HttpPatch("{id:int}/estado")]
        public IActionResult CambiarEstado(int id, [FromBody] PeticionEstado req)
        {
            var (ok, msg) = _bll.CambiarEstado(id, req.Estado);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // POST /api/orden/{id}/inyectores
        [HttpPost("{id:int}/inyectores")]
        public IActionResult AgregarInyector(int id, [FromBody] DetalleInyector d)
        {
            d.IdOrden = id;
            var (ok, msg) = _bll.AgregarInyector(d);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // POST /api/orden/{id}/servicios
        [HttpPost("{id:int}/servicios")]
        public IActionResult AgregarServicio(int id, [FromBody] DetalleServicio d)
        {
            d.IdOrden = id;
            var (ok, msg) = _bll.AgregarServicio(d);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/orden/inyectores/{idDetalle}
        [HttpDelete("inyectores/{idDetalle:int}")]
        public IActionResult EliminarInyector(int idDetalle)
        {
            var (ok, msg) = _bll.EliminarInyector(idDetalle);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/orden/servicios/{idDetalle}
        [HttpDelete("servicios/{idDetalle:int}")]
        public IActionResult EliminarServicio(int idDetalle)
        {
            var (ok, msg) = _bll.EliminarServicio(idDetalle);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        public record PeticionEstado(string Estado);
    }
}
