using System.ComponentModel.DataAnnotations;

namespace AgroExport.Application.DTOs
{
    public class MaterialAlmacenDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; }
        public string AreaNombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = null!;
        public decimal Stock { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateMaterialAlmacenDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El área es obligatoria")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        public string UnidadMedida { get; set; } = null!;

        [Range(0, double.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public decimal Stock { get; set; }
    }

    public class UpdateMaterialAlmacenDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El área es obligatoria")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        public string UnidadMedida { get; set; } = null!;

        [Range(0, double.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public decimal Stock { get; set; }
        public bool Activo { get; set; }
    }
}
