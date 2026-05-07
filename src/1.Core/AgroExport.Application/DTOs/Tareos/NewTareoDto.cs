using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AgroExport.Application.DTOs
{
    public class NewTareoDto
    {
        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("supervisorId")]
        public int SupervisorId { get; set; }

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "Pendiente";
        
        [JsonPropertyName("detalles")]
        public List<NewTareoDetalleDto> Detalles { get; set; } = new List<NewTareoDetalleDto>();
    }

    public class NewTareoDetalleDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("trabajadorId")]
        public int TrabajadorId { get; set; }

        [JsonPropertyName("areaId")]
        public int AreaId { get; set; }

        [JsonPropertyName("actividadId")]
        public int ActividadId { get; set; }

        [JsonPropertyName("tipoSueldoId")]
        public int TipoSueldoId { get; set; }

        [JsonPropertyName("horaInicio")]
        public string HoraInicio { get; set; } = "00:00:00";

        [JsonPropertyName("horaFin")]
        public string HoraFin { get; set; } = "00:00:00";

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

        [JsonPropertyName("observaciones")]
        public string? Observaciones { get; set; }
    }
}
