using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class OrdenBLL
    {
        private readonly OrdenDAL _dal;
        private readonly MecanicoDAL _mecanicoDAL;
        public OrdenBLL(OrdenDAL dal, MecanicoDAL mecanicoDAL) { _dal = dal; _mecanicoDAL = mecanicoDAL; }

        public List<Orden> Listar() => _dal.Listar();
        public List<Orden> ListarPorEstado(string estado) => _dal.ListarPorEstado(estado);
        public Orden? ObtenerPorId(int id) => _dal.ObtenerPorId(id);
        public List<DetalleInyector> ListarInyectoresPorOrden(int id) => _dal.ListarInyectoresPorOrden(id);
        public List<DetalleServicio> ListarServiciosPorOrden(int id) => _dal.ListarServiciosPorOrden(id);

        public (bool exito, string mensaje) Crear(Orden o)
        {
            if (o.IdCliente <= 0)  return (false, "Debe seleccionar un cliente.");
            if (o.IdMecanico <= 0) return (false, "Debe seleccionar un mecánico.");
            int id = _dal.Insertar(o);
            return id > 0 ? (true, $"Orden #{id} creada correctamente.") : (false, "Error al crear la orden.");
        }

        public (bool exito, string mensaje) CambiarEstado(int idOrden, string estado)
        {
            var validos = new[] { "Pendiente", "En Proceso", "Terminado", "Pagado" };
            if (!validos.Contains(estado, StringComparer.OrdinalIgnoreCase)) return (false, "Estado no válido.");
            bool ok = _dal.CambiarEstado(idOrden, estado);
            return ok ? (true, $"Estado actualizado a '{estado}'.") : (false, "Error al cambiar estado.");
        }

        public (bool exito, string mensaje) AgregarInyector(DetalleInyector d)
        {
            if (d.Cantidad <= 0) return (false, "La cantidad debe ser mayor a cero.");
            bool ok = _dal.AgregarInyector(d);
            return ok ? (true, "Inyector agregado.") : (false, "Error al agregar.");
        }

        public (bool exito, string mensaje) AgregarServicio(DetalleServicio d)
        {
            if (d.Cantidad <= 0)       return (false, "La cantidad debe ser mayor a cero.");
            if (d.PrecioUnitario <= 0) return (false, "El precio debe ser mayor a cero.");
            bool ok = _dal.AgregarServicio(d);
            return ok ? (true, "Servicio agregado.") : (false, "Error al agregar.");
        }

        public (bool exito, string mensaje) EliminarInyector(int idDetalle)
        {
            bool ok = _dal.EliminarDetalleInyector(idDetalle);
            return ok ? (true, "Eliminado.") : (false, "Error al eliminar.");
        }

        public (bool exito, string mensaje) EliminarServicio(int idDetalle)
        {
            bool ok = _dal.EliminarDetalleServicio(idDetalle);
            return ok ? (true, "Eliminado.") : (false, "Error al eliminar.");
        }

        public int ObtenerIdMecanicoPrincipal()
        {
            var mecanicos = _mecanicoDAL.Listar().Where(m => m.Activo).ToList();
            return mecanicos.FirstOrDefault()?.IdMecanico ?? 0;
        }
    }
}
