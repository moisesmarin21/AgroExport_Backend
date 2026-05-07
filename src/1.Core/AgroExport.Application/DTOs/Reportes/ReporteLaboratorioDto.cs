namespace AgroExport.Application.DTOs.Reportes
{
    public class ReporteLaboratorioDto
    {
        public int Id { get; set; }
        public string CodigoLote { get; set; } = null!;
        public string Fase { get; set; } = null!;
        public DateTime FechaInicio { get; set; }
        public string Variedad { get; set; } = null!;
        public int CantidadInicial { get; set; }
        public int CantidadActual { get; set; }
        public int DiasEnFase { get; set; }
    }
}
