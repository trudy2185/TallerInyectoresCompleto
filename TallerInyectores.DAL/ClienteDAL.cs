using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class ClienteDAL
    {
        private readonly ConexionDB _conexion;
        public ClienteDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarClientes", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Cliente? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerClientePorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdCliente", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public bool Insertar(Cliente c)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarCliente", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Nombres",   c.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", c.Apellidos);
            cmd.Parameters.AddWithValue("@DNI",       c.DNI);
            cmd.Parameters.AddWithValue("@Telefono",  (object?)c.Telefono  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email",     (object?)c.Email     ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FotoUrl",   (object?)c.FotoUrl   ?? DBNull.Value);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Cliente c)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ActualizarCliente", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
            cmd.Parameters.AddWithValue("@Nombres",   c.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", c.Apellidos);
            cmd.Parameters.AddWithValue("@DNI",       c.DNI);
            cmd.Parameters.AddWithValue("@Telefono",  (object?)c.Telefono  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email",     (object?)c.Email     ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FotoUrl",   (object?)c.FotoUrl   ?? DBNull.Value);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarCliente", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdCliente", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Cliente Mapear(SqlDataReader dr) => new()
        {
            IdCliente     = Convert.ToInt32(dr["IdCliente"]),
            Nombres       = dr["Nombres"].ToString()!,
            Apellidos     = dr["Apellidos"].ToString()!,
            DNI           = dr["DNI"].ToString()!,
            Telefono      = dr["Telefono"]?.ToString() ?? "",
            Email         = dr["Email"]?.ToString()    ?? "",
            FotoUrl       = dr["FotoUrl"]  == DBNull.Value ? null : dr["FotoUrl"].ToString(),
            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
        };
    }
}
