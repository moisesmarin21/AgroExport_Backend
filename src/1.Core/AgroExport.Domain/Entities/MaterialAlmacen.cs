using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class MaterialAlmacen : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; } // FK a Area (Vivero, Laboratorio, etc.)
        public Area? Area { get; set; }
        public string UnidadMedida { get; set; } = null!; // Kg, Litros, Unidades
        public decimal Stock { get; set; }
        public decimal CostoReferencial { get; set; }
        public bool Activo { get; set; } = true;
        public bool IsDeleted { get; set; }
    }
}
