using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class ClienteBLL
    {
        private readonly ClienteDAL _dal;
        public ClienteBLL(ClienteDAL dal) => _dal = dal;
        public List<Cliente> Listar() => _dal.Listar();
        public Cliente? ObtenerPorId(int id) => _dal.ObtenerPorId(id);

        public (bool exito, string mensaje) Guardar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombres))   return (false, "El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(c.Apellidos)) return (false, "El apellido es obligatorio.");
            if (string.IsNullOrWhiteSpace(c.DNI))       return (false, "El DNI es obligatorio.");
            if (c.DNI.Length != 8)                      return (false, "El DNI debe tener 8 dígitos.");
            bool r = c.IdCliente == 0 ? _dal.Insertar(c) : _dal.Actualizar(c);
            return r ? (true, "Cliente guardado correctamente.") : (false, "Error al guardar.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            bool r = _dal.Eliminar(id);
            return r ? (true, "Cliente eliminado.") : (false, "No se pudo eliminar. Puede tener órdenes registradas.");
        }
    }
}
