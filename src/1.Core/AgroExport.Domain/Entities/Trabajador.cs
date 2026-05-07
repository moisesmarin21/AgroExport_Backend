using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Trabajador : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Dni { get; set; } = null!;
        public string? Celular { get; set; }

        // Nuevos campos según diagrama de clases
        public string? Cargo { get; set; }
        public string? CondicionTrabajo { get; set; }
        public string? Direccion { get; set; }
        public string? EmailPersonal { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        // Llaves foráneas
        public int AreaId { get; set; }
        public Area Area { get; set; } = null!;

        // Opcional: Enlace a usuario del sistema (identidad)
        public int? UserId { get; set; }
        public User? User { get; set; }

        public bool Activo { get; set; } = true;
        public decimal TarifaPorCaja { get; set; } // Opcional, si gana por destajo
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
