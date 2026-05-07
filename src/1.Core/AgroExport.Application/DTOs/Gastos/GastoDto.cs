using System;

namespace AgroExport.Application.DTOs.Gastos
{
    public class GastoDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal ImporteTotal { get; set; }
        public bool IncluyeIgv { get; set; }
        public string? Observaciones { get; set; }
        public int? ProveedorId { get; set; }
        public string? ProveedorRazonSocial { get; set; }
        public bool Activo { get; set; }
        
        // Calculated derived date fields for frontend convenience
        public string Dia => Fecha.ToString("dd");
        public string Mes => Fecha.ToString("MM");
        public string Anio => Fecha.ToString("yyyy");
        public int Semana => System.Globalization.ISOWeek.GetWeekOfYear(Fecha);
    }
}

