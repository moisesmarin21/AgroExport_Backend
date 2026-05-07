using AgroExport.Application.DTOs.Dashboard;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Persistence.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;

        public DashboardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var result = new DashboardSummaryDto();

            // 1. KPI: Total Gastos Mes Actual
            result.TotalGastosMesActual = await _context.Gastos
                .Where(g => g.Activo && g.Fecha >= startOfMonth)
                .SumAsync(g => g.ImporteTotal);

            // 2. KPI: Total Pagos Mes Actual
            result.TotalPagosMesActual = await _context.Tareos
                .Where(t => t.Activo && t.Fecha >= startOfMonth && (t.Estado == "Aprobado" || t.Estado == "Pagado"))
                .SumAsync(t => t.TotalCosto);

            // 3. KPI: Lotes Activos
            result.TotalLotesActivos = await _context.LotesMicropropagacion
                .CountAsync(l => l.Activo);

            // 4. KPI: Productos Bajo Stock
            result.ProductosBajoStock = await _context.MaterialesAlmacen
                .CountAsync(m => m.Activo && m.Stock < 10);

            // 5. Chart: Gastos agrupados por Mes
            var sixMonthsAgo = startOfMonth.AddMonths(-5);
            var gastosMeses = await _context.Gastos
                .Where(g => g.Activo && g.Fecha >= sixMonthsAgo)
                .GroupBy(g => new { g.Fecha.Year, g.Fecha.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(x => x.ImporteTotal)
                })
                .ToListAsync();

            result.GastosPorMes = gastosMeses
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .Select(g => new ChartItemDto
                {
                    Label = $"{GetMesAbreviado(g.Month)} {g.Year}",
                    Value = g.Total
                }).ToList();

            // 6. Chart: Tareos agrupados por Actividad
            var pagosActividades = await _context.TareoDetalles
                .Include(t => t.Actividad)
                .Where(t => t.Tareo!.Activo && (t.Tareo!.Estado == "Aprobado" || t.Tareo!.Estado == "Pagado"))
                .GroupBy(t => t.Actividad!.Nombre)
                .Select(g => new ChartItemDto
                {
                    Label = g.Key,
                    Value = g.Sum(x => x.CostoTotal)
                })
                .OrderByDescending(x => x.Value)
                .Take(5)
                .ToListAsync();

            result.PagosPorActividad = pagosActividades;

            // 7. Chart: Lotes de Micropropagación por Fase
            var lotesPorFase = await _context.LotesMicropropagacion
                .Where(l => l.Activo)
                .GroupBy(l => l.Fase)
                .Select(g => new ChartItemDto
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .ToListAsync();

            result.LotesPorFase = lotesPorFase;

            // 8. Table: Materiales con Bajo Stock
            var materialesBajos = await _context.MaterialesAlmacen
                .Where(m => m.Activo && m.Stock < 10)
                .Select(m => new MaterialAlertaDto
                {
                    Material = m.Nombre,
                    StockActual = m.Stock,
                    Area = m.Area != null ? m.Area.Nombre : "N/A"
                })
                .Take(10)
                .ToListAsync();

            result.MaterialesAlerta = materialesBajos;

            // 9. Chart: Movimientos de Almacén por Tipo (Ingreso vs Salida)
            var movimientosTipo = await _context.MovimientosAlmacen
                .GroupBy(m => m.TipoMovimiento)
                .Select(g => new ChartItemDto
                {
                    Label = g.Key, // "Ingreso" o "Salida"
                    Value = g.Sum(x => x.Cantidad)
                })
                .ToListAsync();
            result.MovimientosPorTipo = movimientosTipo;

            // 10. Chart: Tareos Semanales (Costo total en las últimas 4 semanas)
            var fourWeeksAgo = today.AddDays(-28);
            var tareosSemanales = await _context.Tareos
                .Where(t => t.Activo && t.Fecha >= fourWeeksAgo && (t.Estado == "Aprobado" || t.Estado == "Pagado"))
                .ToListAsync(); 
            
            result.TareosSemanales = tareosSemanales
                .GroupBy(t => GetWeekIdentifier(t.Fecha))
                .Select(g => new ChartItemDto
                {
                    Label = g.Key,
                    Value = g.Sum(x => x.TotalCosto)
                })
                .OrderBy(x => x.Label)
                .ToList();

            return result;
        }

        private string GetWeekIdentifier(DateTime date)
        {
            int weekNum = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return $"Sem {weekNum}";
        }

        private string GetMesAbreviado(int mes)
        {
            var meses = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            if (mes >= 1 && mes <= 12) return meses[mes - 1];
            return string.Empty;
        }
    }
}
