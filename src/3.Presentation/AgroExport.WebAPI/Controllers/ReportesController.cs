using AgroExport.Application.DTOs.Reportes;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroExport.WebAPI.Controllers
{
    [Route("api/reportes")]
    [ApiController]
    [Authorize(Roles = "Administrador del Sistema,Gerente")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("laboratorio")]
        public async Task<ActionResult<IEnumerable<ReporteLaboratorioDto>>> GetReporteLaboratorioAsync([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var result = await _reporteService.GetReporteLaboratorioAsync(fechaInicio, fechaFin);
            return Ok(result);
        }

        [HttpGet("pagos-tareos")]
        public async Task<ActionResult<IEnumerable<ReportePagoTareoDto>>> GetReportePagoTareosAsync([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var result = await _reporteService.GetReportePagoTareosAsync(fechaInicio, fechaFin);
            return Ok(result);
        }

        [HttpGet("gastos")]
        public async Task<ActionResult<IEnumerable<ReporteGastoDto>>> GetReporteGastosAsync([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var result = await _reporteService.GetReporteGastosAsync(fechaInicio, fechaFin);
            return Ok(result);
        }

        [HttpGet("actividades-realizadas")]
        public async Task<ActionResult<IEnumerable<ReporteActividadesDto>>> GetReporteActividadesAsync([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var result = await _reporteService.GetReporteActividadesAsync(fechaInicio, fechaFin);
            return Ok(result);
        }
    }
}
