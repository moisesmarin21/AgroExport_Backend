namespace AgroExport.Application.DTOs
{
    public class EsquejeDto
    {
        public int Id { get; set; }
        public string Variedad { get; set; } = null!;
        public string? Origen { get; set; }
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateEsquejeDto
    {
        public string Variedad { get; set; } = null!;
        public string? Origen { get; set; }
        public string? Descripcion { get; set; }
    }

    public class UpdateEsquejeDto
    {
        public string Variedad { get; set; } = null!;
        public string? Origen { get; set; }
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
