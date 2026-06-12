using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// Admin: CRUD completo.
    /// Usuario: solo crear y listar.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InyectorController : ControllerBase
    {
        private readonly InyectorBLL _bll;
        public InyectorController(InyectorBLL bll) => _bll = bll;

        // GET /api/inyector
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/inyector/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var inyector = _bll.ObtenerPorId(id);
            if (inyector == null) return NotFound(new { mensaje = "Inyector no encontrado." });
            return Ok(inyector);
        }

        // POST /api/inyector
        [HttpPost]
        public IActionResult Crear([FromBody] Inyector i)
        {
            i.IdInyector = 0;
            var (ok, msg) = _bll.Guardar(i);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PUT /api/inyector/{id} — solo Admin
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Inyector i)
        {
            i.IdInyector = id;
            var (ok, msg) = _bll.Guardar(i);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/inyector/{id} — solo Admin
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var (ok, msg) = _bll.Eliminar(id);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }
    }
}
