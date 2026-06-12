using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TallerInyectores.Web
{
    public class SoloAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = context.HttpContext.Session.GetInt32("IdRol");
            if (rol == null) { context.Result = new RedirectToActionResult("Index", "Login", null); return; }
            if (rol != 1)    { context.Result = new RedirectToActionResult("Denegado", "Login", null); return; }
        }
    }

    public class UsuarioLogueadoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = context.HttpContext.Session.GetInt32("IdRol");
            if (rol == null) context.Result = new RedirectToActionResult("Index", "Login", null);
        }
    }
}
