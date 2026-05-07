using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AgroExport.Application.DTOs
{
    public class TareoDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("supervisorId")]
        public int SupervisorId { get; set; }

        [JsonPropertyName("supervisorNombre")]
        public string SupervisorNombre { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = string.Empty;

        [JsonPropertyName("totalCosto")]
        public decimal TotalCosto { get; set; }
        
        // Calculated date components for frontend display
        [JsonPropertyName("dia")]
        public int Dia => Fecha.Day;

        [JsonPropertyName("mes")]
        public int Mes => Fecha.Month;

        [JsonPropertyName("anio")]
        public int Anio => Fecha.Year;

        [JsonPropertyName("detalles")]
        public List<TareoDetalleDto> Detalles { get; set; } = new List<TareoDetalleDto>();
    }
}
