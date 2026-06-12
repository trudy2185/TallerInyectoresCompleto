namespace TallerInyectores.Entities
{
    public class DetalleInyector
    {
        public int IdDetalle { get; set; }
        public int IdOrden { get; set; }
        public int IdInyector { get; set; }
        public string ModeloInyector { get; set; } = "";
        public string MarcaInyector { get; set; } = "";
        public int Cantidad { get; set; }
    }
}
