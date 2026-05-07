namespace AgroExport.Application.DTOs
{
    public class ActividadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; }
        public string AreaNombre { get; set; } = null!;
        public bool Activo { get; set; }
    }

    public class CreateActividadDto
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; }
    }

    public class UpdateActividadDto
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; }
        public bool Activo { get; set; }
    }
}
