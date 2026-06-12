using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class ReporteBLL
    {
        private readonly ReporteDAL _dal;
        private readonly ReciboDAL  _reciboDAL;
        public ReporteBLL(ReporteDAL dal, ReciboDAL reciboDAL) { _dal = dal; _reciboDAL = reciboDAL; }

        public ReporteMensual ObtenerPorMes(int mes, int anio)
        {
            var reporte = _dal.ObtenerPorMes(mes, anio);
            reporte.NombreMes = new DateTime(anio, mes, 1).ToString("MMMM yyyy");
            reporte.Titulo    = $"Reporte de {reporte.NombreMes}";
            reporte.Recibos   = _reciboDAL.ListarPorMes(mes, anio);
            return reporte;
        }

        public ReporteMensual ObtenerPorDia(DateTime fecha)
        {
            var reporte = _dal.ObtenerPorDia(fecha);
            reporte.Titulo  = $"Reporte del {fecha:dd/MM/yyyy}";
            reporte.Recibos = _dal.ObtenerRecibosPorDia(fecha);
            return reporte;
        }

        public ReporteMensual ObtenerPorSemana(DateTime fechaInicio)
        {
            var fechaFin = fechaInicio.AddDays(6);
            var reporte  = _dal.ObtenerPorSemana(fechaInicio);
            reporte.Titulo  = $"Semana del {fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}";
            reporte.Recibos = _dal.ObtenerRecibosPorSemana(fechaInicio);
            return reporte;
        }
    }
}
