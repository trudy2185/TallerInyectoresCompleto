using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class InyectorBLL
    {
        private readonly InyectorDAL _dal;
        public InyectorBLL(InyectorDAL dal) => _dal = dal;
        public List<Inyector> Listar() => _dal.Listar();
        public List<Inyector> ListarActivos() => _dal.Listar().Where(i => i.Activo).ToList();
        public Inyector? ObtenerPorId(int id) => _dal.ObtenerPorId(id);

        public (bool exito, string mensaje) Guardar(Inyector i)
        {
            if (string.IsNullOrWhiteSpace(i.Modelo)) return (false, "El modelo es obligatorio.");
            bool ok = i.IdInyector == 0 ? _dal.Insertar(i) : _dal.Actualizar(i);
            return ok ? (true, "Inyector guardado correctamente.") : (false, "Error al guardar.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            bool ok = _dal.Eliminar(id);
            return ok ? (true, "Inyector eliminado.") : (false, "No se pudo eliminar. Puede estar en órdenes.");
        }
    }
}
