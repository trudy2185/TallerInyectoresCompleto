namespace TallerInyectores.Entities
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public decimal PrecioBase { get; set; }
        public bool Activo { get; set; }
    }
}
