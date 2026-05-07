namespace AgroExport.Application.DTOs.Reportes
{
    public class ReportePagoTareoDto
    {
        public int TrabajadorId { get; set; }
        public string NombresApellidos { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public decimal TotalHoras { get; set; }
        public decimal RendimientoTotal { get; set; }
        public decimal SubTotalPago { get; set; }
        public decimal TotalPasaje { get; set; }
        public decimal TotalAlmuerzo { get; set; }
        public decimal ImportePagar { get; set; }
    }
}
