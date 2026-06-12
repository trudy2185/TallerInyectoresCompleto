using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class ReciboBLL
    {
        private readonly ReciboDAL _reciboDAL;
        private readonly OrdenDAL _ordenDAL;
        public ReciboBLL(ReciboDAL reciboDAL, OrdenDAL ordenDAL) { _reciboDAL = reciboDAL; _ordenDAL = ordenDAL; }

        public List<Recibo> Listar() => _reciboDAL.Listar();
        public List<Recibo> ListarPorMes(int mes, int anio) => _reciboDAL.ListarPorMes(mes, anio);

        public Recibo? ObtenerPorId(int id)
        {
            var r = _reciboDAL.ObtenerPorId(id);
            if (r == null) return null;
            r.Inyectores = _ordenDAL.ListarInyectoresPorOrden(r.IdOrden);
            r.Servicios  = _ordenDAL.ListarServiciosPorOrden(r.IdOrden);
            return r;
        }

        public Recibo? ObtenerPorOrden(int idOrden)
        {
            var r = _reciboDAL.ObtenerPorOrden(idOrden);
            if (r == null) return null;
            r.Inyectores = _ordenDAL.ListarInyectoresPorOrden(idOrden);
            r.Servicios  = _ordenDAL.ListarServiciosPorOrden(idOrden);
            return r;
        }

        public (bool exito, string mensaje, int idRecibo) Registrar(int idOrden, decimal monto, string metodoPago, string numOperacion)
        {
            var orden = _ordenDAL.ObtenerPorId(idOrden);
            if (orden == null)              return (false, "Orden no encontrada.", 0);
            if (orden.Estado == "Pagado")   return (false, "Esta orden ya tiene un recibo registrado.", 0);
            if (orden.Estado != "Terminado") return (false, "Solo se puede registrar pago de órdenes con estado 'Terminado'.", 0);
            if (monto <= 0)                 return (false, "El monto debe ser mayor a cero.", 0);

            var recibo = new Recibo { IdOrden = idOrden, Monto = monto, MetodoPago = metodoPago, NumOperacion = numOperacion };
            int id = _reciboDAL.Insertar(recibo);
            if (id > 0)
            {
                _ordenDAL.CambiarEstado(idOrden, "Pagado");
                return (true, "Pago registrado correctamente.", id);
            }
            return (false, "Error al registrar el pago.", 0);
        }
    }
}
