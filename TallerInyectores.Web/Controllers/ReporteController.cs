using Microsoft.AspNetCore.Mvc;
using TallerInyectores.BLL;

namespace TallerInyectores.Web.Controllers
{
    [SoloAdmin]
    public class ReporteController : Controller
    {
        private readonly ReporteBLL _bll;
        public ReporteController(ReporteBLL bll) => _bll = bll;

        public IActionResult Index(string tipo = "mes", int mes = 0, int anio = 0,
                                   string? fecha = null, string? semana = null)
        {
            if (mes == 0)  mes  = DateTime.Now.Month;
            if (anio == 0) anio = DateTime.Now.Year;

            ViewBag.Tipo   = tipo;
            ViewBag.Mes    = mes;
            ViewBag.Anio   = anio;
            ViewBag.Fecha  = fecha  ?? DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.Semana = semana ?? DateTime.Now.ToString("yyyy-'W'ww");

            var reporte = tipo switch
            {
                "dia"    => _bll.ObtenerPorDia(
                                DateTime.TryParse(fecha, out var f) ? f : DateTime.Now),
                "semana" => _bll.ObtenerPorSemana(
                                ObtenerLunesDeSemana(semana ?? "")),
                _        => _bll.ObtenerPorMes(mes, anio)
            };

            return View(reporte);
        }

        public IActionResult DescargarPdf(string tipo = "mes", int mes = 0, int anio = 0,
                                          string? fecha = null, string? semana = null)
        {
            if (mes == 0)  mes  = DateTime.Now.Month;
            if (anio == 0) anio = DateTime.Now.Year;

            var reporte = tipo switch
            {
                "dia"    => _bll.ObtenerPorDia(
                                DateTime.TryParse(fecha, out var f) ? f : DateTime.Now),
                "semana" => _bll.ObtenerPorSemana(
                                ObtenerLunesDeSemana(semana ?? "")),
                _        => _bll.ObtenerPorMes(mes, anio)
            };

            var pdf = PdfGenerator.GenerarReporteMensual(reporte);
            return File(pdf, "application/pdf", $"Reporte_{reporte.Titulo.Replace("/","_").Replace(" ","_")}.pdf");
        }

        private DateTime ObtenerLunesDeSemana(string semanaStr)
        {
            // Formato: 2026-W12
            try
            {
                var partes = semanaStr.Split('-', 'W');
                if (partes.Length >= 2 &&
                    int.TryParse(partes[0], out int anioSem) &&
                    int.TryParse(partes[^1], out int numSem))
                {
                    var enero1 = new DateTime(anioSem, 1, 1);
                    var diasOffset = DayOfWeek.Monday - enero1.DayOfWeek;
                    var primerLunes = enero1.AddDays(diasOffset <= 0 ? diasOffset + 7 : diasOffset);
                    return primerLunes.AddDays((numSem - 1) * 7);
                }
            }
            catch { }
            return DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek + 1);
        }
    }
}
