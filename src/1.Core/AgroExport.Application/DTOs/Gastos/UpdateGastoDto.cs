using System;
using System.ComponentModel.DataAnnotations;

namespace AgroExport.Application.DTOs.Gastos
{
    public class UpdateGastoDto
    {
        [Required]
        public DateTime Fecha { get; set; }
        [Required]
        public int CategoriaId { get; set; }
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        [Required]
        public decimal Cantidad { get; set; }
        [Required]
        public decimal CostoUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal ImporteTotal { get; set; }
        public bool IncluyeIgv { get; set; } = false;
        public string? Observaciones { get; set; }
        public int? ProveedorId { get; set; }
        public bool Activo { get; set; }
    }
}

