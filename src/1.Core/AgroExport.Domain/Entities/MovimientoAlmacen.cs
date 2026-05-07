using System;
using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class MovimientoAlmacen : ISoftDeletable
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty; // "Ingreso" o "Salida"
        public decimal Cantidad { get; set; }
        public string? Observaciones { get; set; }
        public int UsuarioId { get; set; }
        public User? Usuario { get; set; }

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public int MaterialAlmacenId { get; set; }
        public MaterialAlmacen? MaterialAlmacen { get; set; }

        public bool Activo { get; set; } = true;
    }
}
