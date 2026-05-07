using AgroExport.Application.DTOs.Reportes;
using AgroExport.Application.Interfaces;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AgroExport.Persistence.Repositories
{
    public class ReporteService : IReporteService
    {
        private readonly ApplicationDbContext _context;

        public ReporteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReporteLaboratorioDto>> GetReporteLaboratorioAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var pQuery = _context.LotesMicropropagacion
                .Include(l => l.Esqueje)
                .Where(l => l.Activo == true)
                .AsNoTracking();

            if (fechaInicio.HasValue)
                pQuery = pQuery.Where(l => l.FechaInicio >= fechaInicio.Value);
            
            if (fechaFin.HasValue)
                pQuery = pQuery.Where(l => l.FechaInicio <= fechaFin.Value);

            var lotes = await pQuery.ToListAsync();

            return lotes.Select(l => new ReporteLaboratorioDto
            {
                Id = l.Id,
                CodigoLote = l.CodigoLote,
                Fase = l.Fase,
                FechaInicio = l.FechaInicio,
                Variedad = l.Esqueje?.Variedad ?? "N/A",
                CantidadInicial = l.CantidadInicial,
                CantidadActual = l.CantidadInicial, 
                DiasEnFase = (DateTime.Now - l.FechaInicio).Days
            }).ToList();
        }

        public async Task<IEnumerable<ReportePagoTareoDto>> GetReportePagoTareosAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var pQuery = _context.TareoDetalles
                .Include(td => td.Tareo)
                .Include(td => td.Trabajador)
                .Where(td => td.Activo == true && td.Tareo != null && td.Tareo.Activo == true && (td.Tareo.Estado == "Aprobado" || td.Tareo.Estado == "Pagado"))
                .AsNoTracking();

            if (fechaInicio.HasValue)
                pQuery = pQuery.Where(td => td.Tareo!.Fecha >= fechaInicio.Value);
            
            if (fechaFin.HasValue)
                pQuery = pQuery.Where(td => td.Tareo!.Fecha <= fechaFin.Value);

            var detalles = await pQuery.ToListAsync();

            var agrupado = detalles.GroupBy(td => td.TrabajadorId)
                .Select(g => new ReportePagoTareoDto
                {
                    TrabajadorId = g.Key,
                    NombresApellidos = g.First().Trabajador != null ? $"{g.First().Trabajador!.Nombres} {g.First().Trabajador!.Apellidos}" : "N/A",
                    Dni = g.First().Trabajador?.Dni ?? string.Empty,
                    TotalHoras = g.Sum(x => x.CantidadHoras),
                    RendimientoTotal = g.Sum(x => x.RendimientoDestajo),
                    SubTotalPago = g.Sum(x => x.CostoTotal - x.CostoPasaje - x.CostoAlmuerzo),
                    TotalPasaje = g.Sum(x => x.CostoPasaje),
                    TotalAlmuerzo = g.Sum(x => x.CostoAlmuerzo),
                    ImportePagar = g.Sum(x => x.CostoTotal)
                }).OrderBy(r => r.NombresApellidos).ToList();

            return agrupado;
        }

        public async Task<IEnumerable<ReporteGastoDto>> GetReporteGastosAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var pQuery = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.Proveedor)
                .Where(g => g.Activo == true)
                .AsNoTracking();

            if (fechaInicio.HasValue)
                pQuery = pQuery.Where(g => g.Fecha >= fechaInicio.Value);
            
            if (fechaFin.HasValue)
                pQuery = pQuery.Where(g => g.Fecha <= fechaFin.Value);

            var gastos = await pQuery.ToListAsync();

            var agrupado = gastos.GroupBy(g => g.CategoriaId)
                .Select(g => new ReporteGastoDto
                {
                    Categoria = "N/A",
                    RecursoNombre = g.First().Categoria?.Nombre ?? "N/A",
                    ProveedorRazonSocial = g.First().Proveedor?.RazonSocial ?? "Sin Proveedor",
                    CantidadTransacciones = g.Count(),
                    MontoGastadoSinIgv = g.Sum(x => x.SubTotal),
                    MontoIgv = g.Sum(x => x.Igv),
                    MontoTotalGastado = g.Sum(x => x.ImporteTotal)
                }).OrderByDescending(r => r.MontoTotalGastado).ToList();

            return agrupado;
        }

        public async Task<IEnumerable<ReporteActividadesDto>> GetReporteActividadesAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var pQuery = _context.TareoDetalles
                .Include(td => td.Tareo)
                .Include(td => td.Area)
                .Include(td => td.Actividad)
                .Where(td => td.Activo == true && td.Tareo != null && td.Tareo.Activo == true && (td.Tareo.Estado == "Aprobado" || td.Tareo.Estado == "Pagado"))
                .AsNoTracking();

            if (fechaInicio.HasValue)
                pQuery = pQuery.Where(td => td.Tareo!.Fecha >= fechaInicio.Value);
            
            if (fechaFin.HasValue)
                pQuery = pQuery.Where(td => td.Tareo!.Fecha <= fechaFin.Value);

            var detalles = await pQuery.ToListAsync();

            var agrupado = detalles.GroupBy(td => new { td.AreaId, td.ActividadId })
                .Select(g => new ReporteActividadesDto
                {
                    AreaNombre = g.First().Area?.Nombre ?? "Sin Área",
                    ActividadNombre = g.First().Actividad?.Nombre ?? "Sin Actividad",
                    TotalTrabajadoresInvolucrados = g.Select(x => x.TrabajadorId).Distinct().Count(),
                    TotalHorasInvertidas = g.Sum(x => x.CantidadHoras),
                    CostoManoDeObra = g.Sum(x => x.CostoTotal)
                }).OrderByDescending(r => r.CostoManoDeObra).ToList();

            return agrupado;
        }
    }
}

