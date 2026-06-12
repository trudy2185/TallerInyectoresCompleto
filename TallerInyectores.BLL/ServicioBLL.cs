using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class ServicioBLL
    {
        private readonly ServicioDAL _dal;
        public ServicioBLL(ServicioDAL dal) => _dal = dal;
        public List<Servicio> Listar() => _dal.Listar();
        public List<Servicio> ListarActivos() => _dal.Listar().Where(s => s.Activo).ToList();
        public Servicio? ObtenerPorId(int id) => _dal.ObtenerPorId(id);

        public (bool exito, string mensaje) Guardar(Servicio s)
        {
            if (string.IsNullOrWhiteSpace(s.Nombre)) return (false, "El nombre es obligatorio.");
            if (s.PrecioBase <= 0)                   return (false, "El precio debe ser mayor a cero.");
            bool ok = s.IdServicio == 0 ? _dal.Insertar(s) : _dal.Actualizar(s);
            return ok ? (true, "Servicio guardado correctamente.") : (false, "Error al guardar.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            bool ok = _dal.Eliminar(id);
            return ok ? (true, "Servicio eliminado.") : (false, "No se pudo eliminar. Puede estar en órdenes.");
        }
    }
}
