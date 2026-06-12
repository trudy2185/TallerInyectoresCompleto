namespace TallerInyectores.Entities
{
    public class Recibo
    {
        public int IdRecibo { get; set; }
        public int IdOrden { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } = "";
        public string NumOperacion { get; set; } = "";
        public string NombreCliente { get; set; } = "";
        public string DNICliente { get; set; } = "";
        public string NombreMecanico { get; set; } = "";
        public string NumeroRecibo { get; set; } = "";
        public List<DetalleInyector> Inyectores { get; set; } = new();
        public List<DetalleServicio> Servicios { get; set; } = new();
    }
}
