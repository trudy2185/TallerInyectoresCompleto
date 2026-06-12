namespace TallerInyectores.Entities
{
    public class Cliente
    {
        public int     IdCliente     { get; set; }
        public string  Nombres       { get; set; } = "";
        public string  Apellidos     { get; set; } = "";
        public string  DNI           { get; set; } = "";
        public string  Telefono      { get; set; } = "";
        public string  Email         { get; set; } = "";
        public string? FotoUrl       { get; set; }   // ej: /fotos/clientes/12345678.jpg
        public DateTime FechaRegistro { get; set; }
        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }
}
