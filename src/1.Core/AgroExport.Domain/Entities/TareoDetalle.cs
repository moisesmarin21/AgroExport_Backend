using System;

using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class TareoDetalle : ISoftDeletable
    {
        public int Id { get; set; }
        public int TareoId { get; set; }
        public int TrabajadorId { get; set; }
        public int? AreaId { get; set; }
        public int ActividadId { get; set; }
        public int TipoSueldoId { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public TimeSpan? HoraInicioRefrigerio { get; set; }
        public TimeSpan? HoraFinRefrigerio { get; set; }
        public decimal CantidadHoras { get; set; } // Calculated typically
        public decimal RendimientoDestajo { get; set; } // Amount produced if destajo
        public decimal CostoTotal { get; set; } // Horas * Tarifa or Destajo * Tarifa + Pasaje + Almuerzo
        public decimal CostoAlmuerzo { get; set; } = 0;
        public decimal CostoPasaje { get; set; } = 0;
        public decimal Tarifa { get; set; } = 0; // Cost per hour, unit or day
        public string? Observaciones { get; set; }

        public bool Activo { get; set; } = true;

        // Navigation properties
        public Tareo? Tareo { get; set; }
        public Trabajador? Trabajador { get; set; }
        public Area? Area { get; set; }
        public Actividad? Actividad { get; set; }
        public TipoSueldo? TipoSueldo { get; set; }
    }
}
