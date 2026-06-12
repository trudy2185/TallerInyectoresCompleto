using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _dal;
        public UsuarioBLL(UsuarioDAL dal) => _dal = dal;
        public List<Usuario> Listar() => _dal.Listar();
        public Usuario? ObtenerPorId(int id) => _dal.ObtenerPorId(id);
        public List<Rol> ListarRoles() => _dal.ListarRoles();

        public Usuario? Login(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave)) return null;
            return _dal.Login(nombreUsuario, HashClave(clave));
        }

        public (bool exito, string mensaje) Guardar(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.Nombre))        return (false, "El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(u.NombreUsuario)) return (false, "El nombre de usuario es obligatorio.");
            if (u.IdRol <= 0)                               return (false, "Debe seleccionar un rol.");
            if (u.IdUsuario == 0)
            {
                if (string.IsNullOrWhiteSpace(u.Clave)) return (false, "La clave es obligatoria.");
                u.Clave = HashClave(u.Clave);
                bool ok = _dal.Insertar(u);
                return ok ? (true, "Usuario creado correctamente.") : (false, "Error. El nombre de usuario puede estar duplicado.");
            }
            else
            {
                bool ok = _dal.Actualizar(u);
                return ok ? (true, "Usuario actualizado correctamente.") : (false, "Error al actualizar.");
            }
        }

        public (bool exito, string mensaje) CambiarClave(int idUsuario, string nuevaClave)
        {
            if (string.IsNullOrWhiteSpace(nuevaClave)) return (false, "La nueva clave es obligatoria.");
            if (nuevaClave.Length < 4)                 return (false, "La clave debe tener al menos 4 caracteres.");
            bool ok = _dal.CambiarClave(idUsuario, HashClave(nuevaClave));
            return ok ? (true, "Clave cambiada correctamente.") : (false, "Error al cambiar la clave.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            bool ok = _dal.Eliminar(id);
            return ok ? (true, "Usuario eliminado.") : (false, "No se pudo eliminar.");
        }

        private string HashClave(string clave)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(clave);
            return Convert.ToHexString(sha.ComputeHash(bytes)).ToLower();
        }
    }
}
