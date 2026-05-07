namespace AgroExport.Application.DTOs.Reportes
{
    public class ReporteGastoDto
    {
        public string Categoria { get; set; } = string.Empty;
        public string RecursoNombre { get; set; } = string.Empty;
        public string ProveedorRazonSocial { get; set; } = string.Empty;
        public int CantidadTransacciones { get; set; }
        public decimal MontoGastadoSinIgv { get; set; }
        public decimal MontoIgv { get; set; }
        public decimal MontoTotalGastado { get; set; }
    }
}
