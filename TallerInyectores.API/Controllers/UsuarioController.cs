using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;
using TallerInyectores.Entities;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// CRUD de usuarios solo para Administrador.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioBLL _bll;
        public UsuarioController(UsuarioBLL bll) => _bll = bll;

        // GET /api/usuario
        [HttpGet]
        public IActionResult Listar() => Ok(_bll.Listar());

        // GET /api/usuario/roles
        [HttpGet("roles")]
        public IActionResult ListarRoles() => Ok(_bll.ListarRoles());

        // GET /api/usuario/{id}
        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var usuario = _bll.ObtenerPorId(id);
            if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado." });
            return Ok(usuario);
        }

        // POST /api/usuario
        [HttpPost]
        public IActionResult Crear([FromBody] Usuario u)
        {
            u.IdUsuario = 0;
            var (ok, msg) = _bll.Guardar(u);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PUT /api/usuario/{id}
        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Usuario u)
        {
            u.IdUsuario = id;
            var (ok, msg) = _bll.Guardar(u);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // PATCH /api/usuario/{id}/clave
        [HttpPatch("{id:int}/clave")]
        public IActionResult CambiarClave(int id, [FromBody] PeticionClave req)
        {
            var (ok, msg) = _bll.CambiarClave(id, req.NuevaClave);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        // DELETE /api/usuario/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var (ok, msg) = _bll.Eliminar(id);
            return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
        }

        public record PeticionClave(string NuevaClave);
    }
}
