namespace TallerInyectores.Entities
{
    public class Inyector
    {
        public int IdInyector { get; set; }
        public string Modelo { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public bool Activo { get; set; }
    }
}
