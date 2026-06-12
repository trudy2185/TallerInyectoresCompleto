using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class ReciboDAL
    {
        private readonly ConexionDB _conexion;
        public ReciboDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Recibo> Listar()
        {
            var lista = new List<Recibo>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarRecibos", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public List<Recibo> ListarPorMes(int mes, int anio)
        {
            var lista = new List<Recibo>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarRecibosPorMes", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Mes",  mes);
            cmd.Parameters.AddWithValue("@Anio", anio);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Recibo? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerReciboPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdRecibo", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public Recibo? ObtenerPorOrden(int idOrden)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerReciboPorOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden", idOrden);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public int Insertar(Recibo r)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarRecibo", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden",      r.IdOrden);
            cmd.Parameters.AddWithValue("@Monto",        r.Monto);
            cmd.Parameters.AddWithValue("@MetodoPago",   r.MetodoPago);
            cmd.Parameters.AddWithValue("@NumOperacion", (object?)r.NumOperacion ?? DBNull.Value);
            var outId = new SqlParameter("@IdRecibo", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outId);
            con.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(outId.Value);
        }

        private Recibo Mapear(SqlDataReader dr) => new()
        {
            IdRecibo       = Convert.ToInt32(dr["IdRecibo"]),
            IdOrden        = Convert.ToInt32(dr["IdOrden"]),
            FechaPago      = Convert.ToDateTime(dr["FechaPago"]),
            Monto          = Convert.ToDecimal(dr["Monto"]),
            MetodoPago     = dr["MetodoPago"].ToString()!,
            NumOperacion   = dr["NumOperacion"]?.ToString() ?? "",
            NumeroRecibo   = dr["NumeroRecibo"]?.ToString() ?? "",
            NombreCliente  = dr.HasColumn("NombreCliente") ? dr["NombreCliente"].ToString()! : "",
            DNICliente     = dr.HasColumn("DNICliente") ? dr["DNICliente"].ToString()! : "",
            NombreMecanico = dr.HasColumn("NombreMecanico") ? dr["NombreMecanico"].ToString()! : ""
        };
    }
}
