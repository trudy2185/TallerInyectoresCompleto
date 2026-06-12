namespace TallerInyectores.Entities
{
    public class DetalleServicio
    {
        public int IdDetalle { get; set; }
        public int IdOrden { get; set; }
        public int IdServicio { get; set; }
        public string NombreServicio { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
