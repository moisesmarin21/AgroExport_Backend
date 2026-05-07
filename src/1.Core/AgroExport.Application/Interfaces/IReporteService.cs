using AgroExport.Application.DTOs.Reportes;

namespace AgroExport.Application.Interfaces
{
    public interface IReporteService
    {
        Task<IEnumerable<ReporteLaboratorioDto>> GetReporteLaboratorioAsync(DateTime? fechaInicio, DateTime? fechaFin);
        Task<IEnumerable<ReportePagoTareoDto>> GetReportePagoTareosAsync(DateTime? fechaInicio, DateTime? fechaFin);
        Task<IEnumerable<ReporteGastoDto>> GetReporteGastosAsync(DateTime? fechaInicio, DateTime? fechaFin);
        Task<IEnumerable<ReporteActividadesDto>> GetReporteActividadesAsync(DateTime? fechaInicio, DateTime? fechaFin);
    }
}
