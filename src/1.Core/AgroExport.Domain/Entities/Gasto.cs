using System;

namespace AgroExport.Domain.Entities
{
    public class Gasto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal ImporteTotal { get; set; }
        public bool IncluyeIgv { get; set; } = false;
        public string? Observaciones { get; set; }
        public int? ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
        public bool Activo { get; set; } = true;
    }
}

