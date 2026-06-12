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
    public class MecanicoController : ControllerBase
    {
        private readonly MecanicoBLL _bll;
        public MecanicoController(MecanicoBLL bll) => _bll = bll;

        // GET /api/mecanico
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/mecanico/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var mecanico = _bll.ObtenerPorId(id);
            if (mecanico == null) return NotFound(new { mensaje = "Mecánico no encontrado." });
            return Ok(mecanico);
        }

        // POST /api/mecanico
        [HttpPost]
        public IActionResult Crear([FromBody] Mecanico m)
        {
            m.IdMecanico = 0;
            var (ok, msg) = _bll.Guardar(m);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PUT /api/mecanico/{id}
        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Mecanico m)
        {
            m.IdMecanico = id;
            var (ok, msg) = _bll.Guardar(m);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/mecanico/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var (ok, msg) = _bll.Eliminar(id);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }
    }
}
