using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class MecanicoDAL
    {
        private readonly ConexionDB _conexion;
        public MecanicoDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Mecanico> Listar()
        {
            var lista = new List<Mecanico>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarMecanicos", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Mecanico? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerMecanicoPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdMecanico", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public bool Insertar(Mecanico m)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarMecanico", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Nombres",      m.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos",    m.Apellidos);
            cmd.Parameters.AddWithValue("@Especialidad", (object?)m.Especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono",     (object?)m.Telefono ?? DBNull.Value);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Mecanico m)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ActualizarMecanico", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdMecanico",   m.IdMecanico);
            cmd.Parameters.AddWithValue("@Nombres",      m.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos",    m.Apellidos);
            cmd.Parameters.AddWithValue("@Especialidad", (object?)m.Especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono",     (object?)m.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo",       m.Activo);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarMecanico", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdMecanico", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Mecanico Mapear(SqlDataReader dr) => new()
        {
            IdMecanico   = Convert.ToInt32(dr["IdMecanico"]),
            Nombres      = dr["Nombres"].ToString()!,
            Apellidos    = dr["Apellidos"].ToString()!,
            Especialidad = dr["Especialidad"]?.ToString() ?? "",
            Telefono     = dr["Telefono"]?.ToString() ?? "",
            Activo       = Convert.ToBoolean(dr["Activo"])
        };
    }
}
