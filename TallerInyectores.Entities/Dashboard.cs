namespace TallerInyectores.Entities
{
    public class Dashboard
    {
        public int OrdenesTotalHoy { get; set; }
        public int OrdenesPendientes { get; set; }
        public int OrdenesEnProceso { get; set; }
        public int OrdenesTerminadas { get; set; }
        public int OrdenesPagadas { get; set; }
        public decimal IngresosMes { get; set; }
        public int TotalClientes { get; set; }
        public List<Orden> UltimasOrdenes { get; set; } = new();
    }
}
