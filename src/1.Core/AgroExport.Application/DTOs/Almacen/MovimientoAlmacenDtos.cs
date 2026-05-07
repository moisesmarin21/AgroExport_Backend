using System;

namespace AgroExport.Application.DTOs.Almacen
{
    public class MovimientoAlmacenDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public string? Observaciones { get; set; }
        
        public int AreaId { get; set; }
        public string AreaNombre { get; set; } = string.Empty;

        public int MaterialAlmacenId { get; set; }
        public string MaterialAlmacenNombre { get; set; } = string.Empty;
        
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;

        public bool Activo { get; set; }
    }

    public class NewMovimientoAlmacenDto
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string TipoMovimiento { get; set; } = string.Empty; // "Ingreso" o "Salida"
        public decimal Cantidad { get; set; }
        public string? Observaciones { get; set; }
        public int AreaId { get; set; }
        public int MaterialAlmacenId { get; set; }
        public int UsuarioId { get; set; }
    }
}
