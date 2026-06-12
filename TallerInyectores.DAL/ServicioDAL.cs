using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class ServicioDAL
    {
        private readonly ConexionDB _conexion;
        public ServicioDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Servicio> Listar()
        {
            var lista = new List<Servicio>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarServicios", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Servicio? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerServicioPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdServicio", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public bool Insertar(Servicio s)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarServicio", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Nombre",      s.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)s.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PrecioBase",  s.PrecioBase);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Servicio s)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ActualizarServicio", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdServicio",  s.IdServicio);
            cmd.Parameters.AddWithValue("@Nombre",      s.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)s.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PrecioBase",  s.PrecioBase);
            cmd.Parameters.AddWithValue("@Activo",      s.Activo);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarServicio", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdServicio", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Servicio Mapear(SqlDataReader dr) => new()
        {
            IdServicio  = Convert.ToInt32(dr["IdServicio"]),
            Nombre      = dr["Nombre"].ToString()!,
            Descripcion = dr["Descripcion"]?.ToString() ?? "",
            PrecioBase  = Convert.ToDecimal(dr["PrecioBase"]),
            Activo      = Convert.ToBoolean(dr["Activo"])
        };
    }
}
