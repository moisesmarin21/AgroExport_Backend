using System.Collections.Generic;

namespace AgroExport.Application.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public decimal TotalGastosMesActual { get; set; }
        public decimal TotalPagosMesActual { get; set; }
        public int TotalLotesActivos { get; set; }
        public int ProductosBajoStock { get; set; }

        public List<ChartItemDto> GastosPorMes { get; set; } = new();
        public List<ChartItemDto> PagosPorActividad { get; set; } = new();
        public List<ChartItemDto> LotesPorFase { get; set; } = new();
        public List<ChartItemDto> MovimientosPorTipo { get; set; } = new();
        public List<ChartItemDto> TareosSemanales { get; set; } = new();
        public List<MaterialAlertaDto> MaterialesAlerta { get; set; } = new();
    }

    public class ChartItemDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class MaterialAlertaDto
    {
        public string Material { get; set; } = string.Empty;
        public decimal StockActual { get; set; }
        public string Area { get; set; } = string.Empty;
    }
}
