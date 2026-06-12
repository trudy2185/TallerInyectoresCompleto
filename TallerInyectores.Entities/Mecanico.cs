namespace TallerInyectores.Entities
{
    public class Mecanico
    {
        public int IdMecanico { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string Especialidad { get; set; } = "";
        public string Telefono { get; set; } = "";
        public bool Activo { get; set; }
        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }
}
