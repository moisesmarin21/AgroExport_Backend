using System;

namespace AgroExport.Domain.Common
{
    public class PaginationParams
    {
        private const int MaxPageSize = 50;

        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        // Filters
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public string? Estado { get; set; }
        
        public string? Busqueda { get; set; } // General search term

        // Additional filters for specific entities
        public int? CategoriaId { get; set; }
        public int? ProveedorId { get; set; }
        public string? TipoMovimiento { get; set; }
        public int? AreaId { get; set; }
        public int? MaterialId { get; set; }
    }
}
