namespace AgroExport.Application.DTOs
{
    public class TipoSueldoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string UnidadMedida { get; set; } = null!;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateTipoSueldoDto
    {
        public string Nombre { get; set; } = null!;
        public string UnidadMedida { get; set; } = null!;
        public string? Descripcion { get; set; }
    }

    public class UpdateTipoSueldoDto
    {
        public string Nombre { get; set; } = null!;
        public string UnidadMedida { get; set; } = null!;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
