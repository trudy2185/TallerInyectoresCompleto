namespace TallerInyectores.Entities
{
    public class ReporteMensual
    {
        public int Mes { get; set; }
        public int Anio { get; set; }
        public string NombreMes { get; set; } = "";
        public string TipoFiltro { get; set; } = "mes";
        public string FechaFiltro { get; set; } = "";
        public string Titulo { get; set; } = "";
        public int TotalOrdenes { get; set; }
        public int OrdenesAtendidas { get; set; }
        public decimal IngresoTotal { get; set; }
        public List<Recibo> Recibos { get; set; } = new();
        public List<ItemReporte> ServiciosMasUsados { get; set; } = new();
        public List<ItemReporte> InyectoresMasAtendidos { get; set; } = new();
    }

    public class ItemReporte
    {
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }
}
