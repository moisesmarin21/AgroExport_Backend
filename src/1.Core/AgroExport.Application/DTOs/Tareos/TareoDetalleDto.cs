using System;
using System.Text.Json.Serialization;

namespace AgroExport.Application.DTOs
{
    public class TareoDetalleDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("tareoId")]
        public int TareoId { get; set; }

        [JsonPropertyName("trabajadorId")]
        public int TrabajadorId { get; set; }

        [JsonPropertyName("trabajadorNombre")]
        public string TrabajadorNombre { get; set; } = string.Empty;

        [JsonPropertyName("areaId")]
        public int? AreaId { get; set; }

        [JsonPropertyName("areaNombre")]
        public string AreaNombre { get; set; } = string.Empty;

        [JsonPropertyName("actividadId")]
        public int ActividadId { get; set; }

        [JsonPropertyName("actividadNombre")]
        public string ActividadNombre { get; set; } = string.Empty;

        [JsonPropertyName("tipoSueldoId")]
        public int TipoSueldoId { get; set; }

        [JsonPropertyName("tipoSueldoNombre")]
        public string TipoSueldoNombre { get; set; } = string.Empty;

        [JsonPropertyName("horaInicio")]
        public string HoraInicio { get; set; } = string.Empty;

        [JsonPropertyName("horaFin")]
        public string HoraFin { get; set; } = string.Empty;

        [JsonPropertyName("horaInicioRefrigerio")]
        public string? HoraInicioRefrigerio { get; set; }

        [JsonPropertyName("horaFinRefrigerio")]
        public string? HoraFinRefrigerio { get; set; }

        [JsonPropertyName("cantidadHoras")]
        public decimal CantidadHoras { get; set; }

        [JsonPropertyName("rendimientoDestajo")]
        public decimal RendimientoDestajo { get; set; }

        [JsonPropertyName("costoPasaje")]
        public decimal CostoPasaje { get; set; }

        [JsonPropertyName("costoAlmuerzo")]
        public decimal CostoAlmuerzo { get; set; }

        [JsonPropertyName("tarifa")]
        public decimal Tarifa { get; set; }

        [JsonPropertyName("costoTotal")]
        public decimal CostoTotal { get; set; }

        [JsonPropertyName("observaciones")]
        public string? Observaciones { get; set; }
    }
}
