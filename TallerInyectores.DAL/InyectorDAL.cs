using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class InyectorDAL
    {
        private readonly ConexionDB _conexion;
        public InyectorDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Inyector> Listar()
        {
            var lista = new List<Inyector>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarInyectores", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Inyector? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerInyectorPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdInyector", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public bool Insertar(Inyector i)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarInyector", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Modelo",      i.Modelo);
            cmd.Parameters.AddWithValue("@Marca",       (object?)i.Marca ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)i.Descripcion ?? DBNull.Value);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Inyector i)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ActualizarInyector", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdInyector",  i.IdInyector);
            cmd.Parameters.AddWithValue("@Modelo",      i.Modelo);
            cmd.Parameters.AddWithValue("@Marca",       (object?)i.Marca ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)i.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo",      i.Activo);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarInyector", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdInyector", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Inyector Mapear(SqlDataReader dr) => new()
        {
            IdInyector  = Convert.ToInt32(dr["IdInyector"]),
            Modelo      = dr["Modelo"].ToString()!,
            Marca       = dr["Marca"]?.ToString() ?? "",
            Descripcion = dr["Descripcion"]?.ToString() ?? "",
            Activo      = Convert.ToBoolean(dr["Activo"])
        };
    }
}
