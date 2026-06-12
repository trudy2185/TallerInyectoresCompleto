using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.API.Controllers
{
    /// <summary>
    /// Catálogos que la app descarga para mostrar en dropdowns
    /// y guardar localmente en Room (SQLite).
    /// Accesible para Admin y Usuario.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogoController : ControllerBase
    {
        private readonly InyectorBLL  _inyectorBLL;
        private readonly ServicioBLL  _servicioBLL;
        private readonly MecanicoBLL  _mecanicoBLL;
        private readonly ClienteBLL   _clienteBLL;

        public CatalogoController(InyectorBLL inyectorBLL, ServicioBLL servicioBLL,
            MecanicoBLL mecanicoBLL, ClienteBLL clienteBLL)
        {
            _inyectorBLL = inyectorBLL;
            _servicioBLL = servicioBLL;
            _mecanicoBLL = mecanicoBLL;
            _clienteBLL  = clienteBLL;
        }

        // GET /api/catalogo/inyectores
        [HttpGet("inyectores")]
        public IActionResult Inyectores() => Ok(_inyectorBLL.ListarActivos());

        // GET /api/catalogo/servicios
        [HttpGet("servicios")]
        public IActionResult Servicios() => Ok(_servicioBLL.ListarActivos());

        // GET /api/catalogo/mecanicos
        [HttpGet("mecanicos")]
        public IActionResult Mecanicos() => Ok(_mecanicoBLL.ListarActivos());

        // GET /api/catalogo/clientes
        [HttpGet("clientes")]
        public IActionResult Clientes() => Ok(_clienteBLL.Listar());

        // GET /api/catalogo/todo — descarga todo en una sola llamada (sync inicial)
        [HttpGet("todo")]
        public IActionResult Todo() => Ok(new
        {
            inyectores = _inyectorBLL.ListarActivos(),
            servicios  = _servicioBLL.ListarActivos(),
            mecanicos  = _mecanicoBLL.ListarActivos(),
            clientes   = _clienteBLL.Listar()
        });
    }
}
