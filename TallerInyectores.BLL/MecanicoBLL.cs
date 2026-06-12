using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class MecanicoBLL
    {
        private readonly MecanicoDAL _dal;
        public MecanicoBLL(MecanicoDAL dal) => _dal = dal;
        public List<Mecanico> Listar() => _dal.Listar();
        public List<Mecanico> ListarActivos() => _dal.Listar().Where(m => m.Activo).ToList();
        public Mecanico? ObtenerPorId(int id) => _dal.ObtenerPorId(id);

        public (bool exito, string mensaje) Guardar(Mecanico m)
        {
            if (string.IsNullOrWhiteSpace(m.Nombres))   return (false, "El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(m.Apellidos)) return (false, "El apellido es obligatorio.");
            bool r = m.IdMecanico == 0 ? _dal.Insertar(m) : _dal.Actualizar(m);
            return r ? (true, "Mecánico guardado correctamente.") : (false, "Error al guardar.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            bool r = _dal.Eliminar(id);
            return r ? (true, "Mecánico eliminado.") : (false, "No se pudo eliminar. Puede tener órdenes asignadas.");
        }
    }
}
