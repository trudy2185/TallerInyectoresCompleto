using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// CRUD completo solo para Administrador.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioController : ControllerBase
    {
        private readonly ServicioBLL _bll;
        public ServicioController(ServicioBLL bll) => _bll = bll;

        // GET /api/servicio
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/servicio/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var servicio = _bll.ObtenerPorId(id);
            if (servicio == null) return NotFound(new { mensaje = "Servicio no encontrado." });
            return Ok(servicio);
        }

        // POST /api/servicio
        [HttpPost]
        public IActionResult Crear([FromBody] Servicio s)
        {
            s.IdServicio = 0;
            var (ok, msg) = _bll.Guardar(s);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PUT /api/servicio/{id}
        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Servicio s)
        {
            s.IdServicio = id;
            var (ok, msg) = _bll.Guardar(s);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/servicio/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var (ok, msg) = _bll.Eliminar(id);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }
    }
}
