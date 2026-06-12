using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class OrdenDAL
    {
        private readonly ConexionDB _conexion;
        public OrdenDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Orden> Listar()
        {
            var lista = new List<Orden>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarOrdenes", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public List<Orden> ListarPorEstado(string estado)
        {
            var lista = new List<Orden>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarOrdenesPorEstado", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Estado", estado);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Orden? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerOrdenPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public int Insertar(Orden o)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdCliente",     o.IdCliente);
            cmd.Parameters.AddWithValue("@IdMecanico",    o.IdMecanico);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)o.Observaciones ?? DBNull.Value);
            var outId = new SqlParameter("@IdOrden", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outId);
            con.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(outId.Value);
        }

        public bool CambiarEstado(int idOrden, string estado)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_CambiarEstadoOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden", idOrden);
            cmd.Parameters.AddWithValue("@Estado",  estado);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool AgregarInyector(DetalleInyector d)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_AgregarInyectorOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden",    d.IdOrden);
            cmd.Parameters.AddWithValue("@IdInyector", d.IdInyector);
            cmd.Parameters.AddWithValue("@Cantidad",   d.Cantidad);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool AgregarServicio(DetalleServicio d)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_AgregarServicioOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden",        d.IdOrden);
            cmd.Parameters.AddWithValue("@IdServicio",     d.IdServicio);
            cmd.Parameters.AddWithValue("@Cantidad",       d.Cantidad);
            cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarDetalleInyector(int idDetalle)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarDetalleInyector", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdDetalle", idDetalle);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarDetalleServicio(int idDetalle)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarDetalleServicio", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdDetalle", idDetalle);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<DetalleInyector> ListarInyectoresPorOrden(int idOrden)
        {
            var lista = new List<DetalleInyector>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarInyectoresPorOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden", idOrden);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new DetalleInyector
                {
                    IdDetalle      = Convert.ToInt32(dr["IdDetalle"]),
                    IdOrden        = idOrden,
                    IdInyector     = Convert.ToInt32(dr["IdInyector"]),
                    ModeloInyector = dr["Modelo"].ToString()!,
                    MarcaInyector  = dr["Marca"]?.ToString() ?? "",
                    Cantidad       = Convert.ToInt32(dr["Cantidad"])
                });
            return lista;
        }

        public List<DetalleServicio> ListarServiciosPorOrden(int idOrden)
        {
            var lista = new List<DetalleServicio>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarServiciosPorOrden", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdOrden", idOrden);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new DetalleServicio
                {
                    IdDetalle      = Convert.ToInt32(dr["IdDetalle"]),
                    IdOrden        = idOrden,
                    IdServicio     = Convert.ToInt32(dr["IdServicio"]),
                    NombreServicio = dr["NombreServicio"].ToString()!,
                    Cantidad       = Convert.ToInt32(dr["Cantidad"]),
                    PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"])
                });
            return lista;
        }

        private Orden Mapear(SqlDataReader dr) => new()
        {
            IdOrden        = Convert.ToInt32(dr["IdOrden"]),
            IdCliente      = Convert.ToInt32(dr["IdCliente"]),
            IdMecanico     = Convert.ToInt32(dr["IdMecanico"]),
            FechaIngreso   = Convert.ToDateTime(dr["FechaIngreso"]),
            FechaSalida    = dr["FechaSalida"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaSalida"]),
            Observaciones  = dr["Observaciones"]?.ToString() ?? "",
            Estado         = dr["Estado"].ToString()!,
            Total          = Convert.ToDecimal(dr["Total"]),
            NombreCliente  = dr.HasColumn("NombreCliente") ? dr["NombreCliente"].ToString()! : "",
            NombreMecanico = dr.HasColumn("NombreMecanico") ? dr["NombreMecanico"].ToString()! : ""
        };
    }
}
