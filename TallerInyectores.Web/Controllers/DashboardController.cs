using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.Web.Controllers
{
    [SoloAdmin]
    public class DashboardController : Controller
    {
        private readonly DashboardBLL _bll;
        public DashboardController(DashboardBLL bll) => _bll = bll;
        public IActionResult Index() => View(_bll.ObtenerDashboard());
    }
}
