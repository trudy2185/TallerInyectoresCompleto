namespace TallerInyectores.Entities
{
    public class Orden
    {
        public int IdOrden { get; set; }
        public int IdCliente { get; set; }
        public int IdMecanico { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaSalida { get; set; }
        public string Observaciones { get; set; } = "";
        public string Estado { get; set; } = "Pendiente";
        public decimal Total { get; set; }
        public string NombreCliente { get; set; } = "";
        public string NombreMecanico { get; set; } = "";
        public List<DetalleInyector> Inyectores { get; set; } = new();
        public List<DetalleServicio> Servicios { get; set; } = new();
    }
}
