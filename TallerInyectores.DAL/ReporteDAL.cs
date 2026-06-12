using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class ReporteDAL
    {
        private readonly ConexionDB _conexion;
        public ReporteDAL(ConexionDB conexion) => _conexion = conexion;

        public ReporteMensual ObtenerPorMes(int mes, int anio)
        {
            var reporte = new ReporteMensual { Mes = mes, Anio = anio, TipoFiltro = "mes" };
            using var con = _conexion.ObtenerConexion();
            con.Open();
            using (var cmd = new SqlCommand("sp_ReporteMensual", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Mes",  mes);
                cmd.Parameters.AddWithValue("@Anio", anio);
                using var dr = cmd.ExecuteReader();
                if (dr.Read()) { reporte.TotalOrdenes = Convert.ToInt32(dr["TotalOrdenes"]); reporte.OrdenesAtendidas = Convert.ToInt32(dr["OrdenesAtendidas"]); reporte.IngresoTotal = Convert.ToDecimal(dr["IngresoTotal"]); }
            }
            using (var cmd = new SqlCommand("sp_ServiciosMasUsadosMes", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Mes",  mes);
                cmd.Parameters.AddWithValue("@Anio", anio);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.ServiciosMasUsados.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]), Total = Convert.ToDecimal(dr["Total"]) });
            }
            using (var cmd = new SqlCommand("sp_InyectoresMasAtendidosMes", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Mes",  mes);
                cmd.Parameters.AddWithValue("@Anio", anio);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.InyectoresMasAtendidos.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]) });
            }
            return reporte;
        }

        public ReporteMensual ObtenerPorDia(DateTime fecha)
        {
            var reporte = new ReporteMensual { TipoFiltro = "dia", FechaFiltro = fecha.ToString("yyyy-MM-dd") };
            using var con = _conexion.ObtenerConexion();
            con.Open();
            using (var cmd = new SqlCommand("sp_ReportePorDia", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                using var dr = cmd.ExecuteReader();
                if (dr.Read()) { reporte.TotalOrdenes = Convert.ToInt32(dr["TotalOrdenes"]); reporte.OrdenesAtendidas = Convert.ToInt32(dr["OrdenesAtendidas"]); reporte.IngresoTotal = Convert.ToDecimal(dr["IngresoTotal"]); }
            }
            using (var cmd = new SqlCommand("sp_ServiciosPorDia", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.ServiciosMasUsados.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]), Total = Convert.ToDecimal(dr["Total"]) });
            }
            using (var cmd = new SqlCommand("sp_InyectoresPorDia", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.InyectoresMasAtendidos.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]) });
            }
            return reporte;
        }

        public ReporteMensual ObtenerPorSemana(DateTime fechaInicio)
        {
            var fechaFin = fechaInicio.AddDays(6);
            var reporte = new ReporteMensual { TipoFiltro = "semana", FechaFiltro = fechaInicio.ToString("yyyy-MM-dd") };
            using var con = _conexion.ObtenerConexion();
            con.Open();
            using (var cmd = new SqlCommand("sp_ReportePorSemana", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@FechaFin",    fechaFin.Date);
                using var dr = cmd.ExecuteReader();
                if (dr.Read()) { reporte.TotalOrdenes = Convert.ToInt32(dr["TotalOrdenes"]); reporte.OrdenesAtendidas = Convert.ToInt32(dr["OrdenesAtendidas"]); reporte.IngresoTotal = Convert.ToDecimal(dr["IngresoTotal"]); }
            }
            using (var cmd = new SqlCommand("sp_ServiciosPorSemana", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@FechaFin",    fechaFin.Date);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.ServiciosMasUsados.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]), Total = Convert.ToDecimal(dr["Total"]) });
            }
            using (var cmd = new SqlCommand("sp_InyectoresPorSemana", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@FechaFin",    fechaFin.Date);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) reporte.InyectoresMasAtendidos.Add(new ItemReporte { Nombre = dr["Nombre"].ToString()!, Cantidad = Convert.ToInt32(dr["Cantidad"]) });
            }
            return reporte;
        }

        public List<Recibo> ObtenerRecibosPorDia(DateTime fecha)
        {
            var lista = new List<Recibo>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_RecibosPorDia", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearRecibo(dr));
            return lista;
        }

        public List<Recibo> ObtenerRecibosPorSemana(DateTime fechaInicio)
        {
            var lista = new List<Recibo>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_RecibosPorSemana", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
            cmd.Parameters.AddWithValue("@FechaFin",    fechaInicio.AddDays(6).Date);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearRecibo(dr));
            return lista;
        }

        private Recibo MapearRecibo(SqlDataReader dr) => new()
        {
            IdRecibo       = Convert.ToInt32(dr["IdRecibo"]),
            IdOrden        = Convert.ToInt32(dr["IdOrden"]),
            FechaPago      = Convert.ToDateTime(dr["FechaPago"]),
            Monto          = Convert.ToDecimal(dr["Monto"]),
            MetodoPago     = dr["MetodoPago"].ToString()!,
            NumOperacion   = dr["NumOperacion"]?.ToString() ?? "",
            NumeroRecibo   = dr["NumeroRecibo"]?.ToString() ?? "",
            NombreCliente  = dr["NombreCliente"].ToString()!,
            DNICliente     = dr["DNICliente"].ToString()!,
            NombreMecanico = dr["NombreMecanico"].ToString()!
        };
    }
}
