using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class UsuarioDAL
    {
        private readonly ConexionDB _conexion;
        public UsuarioDAL(ConexionDB conexion) => _conexion = conexion;

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarUsuarios", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Usuario? ObtenerPorId(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ObtenerUsuarioPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public Usuario? Login(string nombreUsuario, string clave)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Login", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
            cmd.Parameters.AddWithValue("@Clave", clave);
            con.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public bool Insertar(Usuario u)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_InsertarUsuario", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Nombre",        u.Nombre);
            cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@Clave",         u.Clave);
            cmd.Parameters.AddWithValue("@IdRol",         u.IdRol);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Usuario u)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ActualizarUsuario", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario",     u.IdUsuario);
            cmd.Parameters.AddWithValue("@Nombre",        u.Nombre);
            cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@IdRol",         u.IdRol);
            cmd.Parameters.AddWithValue("@Activo",        u.Activo);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarClave(int idUsuario, string nuevaClave)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_CambiarClave", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario",  idUsuario);
            cmd.Parameters.AddWithValue("@NuevaClave", nuevaClave);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_EliminarUsuario", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Rol> ListarRoles()
        {
            var lista = new List<Rol>();
            using var con = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_ListarRoles", con) { CommandType = CommandType.StoredProcedure };
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new Rol { IdRol = Convert.ToInt32(dr["IdRol"]), Nombre = dr["Nombre"].ToString()! });
            return lista;
        }

        private Usuario Mapear(SqlDataReader dr) => new()
        {
            IdUsuario     = Convert.ToInt32(dr["IdUsuario"]),
            Nombre        = dr["Nombre"].ToString()!,
            NombreUsuario = dr["NombreUsuario"].ToString()!,
            IdRol         = Convert.ToInt32(dr["IdRol"]),
            NombreRol     = dr.HasColumn("NombreRol") ? dr["NombreRol"].ToString()! : "",
            Activo        = Convert.ToBoolean(dr["Activo"])
        };
    }
}
