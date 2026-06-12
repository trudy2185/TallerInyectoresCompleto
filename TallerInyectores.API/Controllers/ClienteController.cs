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
    public class ClienteController : ControllerBase
    {
        private readonly ClienteBLL _bll;
        public ClienteController(ClienteBLL bll) => _bll = bll;

        // GET /api/cliente
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/cliente/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var cliente = _bll.ObtenerPorId(id);
            if (cliente == null) return NotFound(new { mensaje = "Cliente no encontrado." });
            return Ok(cliente);
        }

        // POST /api/cliente
        [HttpPost]
        public IActionResult Crear([FromBody] Cliente c)
        {
            c.IdCliente = 0;
            var (ok, msg) = _bll.Guardar(c);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PUT /api/cliente/{id} — solo Admin
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Cliente c)
        {
            c.IdCliente = id;
            var (ok, msg) = _bll.Guardar(c);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/cliente/{id} — solo Admin
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var (ok, msg) = _bll.Eliminar(id);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }
    }
}
