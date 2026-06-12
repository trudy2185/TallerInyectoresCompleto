using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TallerInyectores.BLL;

namespace TallerInyectores.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioBLL _bll;
        private readonly IConfiguration _config;

        public AuthController(UsuarioBLL bll, IConfiguration config)
        { _bll = bll; _config = config; }

        public record PeticionLogin(string NombreUsuario, string Clave);
        public record RespuestaLogin(string Token, string Nombre, string Rol, int IdUsuario);

        [HttpPost("login")]
        public IActionResult Login([FromBody] PeticionLogin req)
        {
            var usuario = _bll.Login(req.NombreUsuario, req.Clave);
            if (usuario == null)
                return Unauthorized(new { mensaje = "Usuario o clave incorrectos." });

            // Admin (IdRol=1) y Usuario (IdRol=2) pueden usar la app móvil
            if (usuario.IdRol != 1 && usuario.IdRol != 2)
                return Unauthorized(new { mensaje = "Sin permiso para la app móvil." });

            var key    = _config["Jwt:Key"] ?? "TallerInyectores_SuperSecreto_2025!";
            var secKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds  = new SigningCredentials(secKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name,           usuario.Nombre),
                new Claim(ClaimTypes.Role,           usuario.NombreRol)
            };

            var token = new JwtSecurityToken(
                claims:            claims,
                expires:           DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return Ok(new RespuestaLogin(
                new JwtSecurityTokenHandler().WriteToken(token),
                usuario.Nombre,
                usuario.NombreRol,
                usuario.IdUsuario
            ));
        }
    }
}
