namespace AgroExport.Application.DTOs
{
    public class ContenedorDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Material { get; set; } = null!;
        public string TipoUso { get; set; } = null!;
        public decimal Capacidad { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateContenedorDto
    {
        public string Nombre { get; set; } = null!;
        public string Material { get; set; } = null!;
        public string TipoUso { get; set; } = null!;
        public decimal Capacidad { get; set; }
    }

    public class UpdateContenedorDto
    {
        public string Nombre { get; set; } = null!;
        public string Material { get; set; } = null!;
        public string TipoUso { get; set; } = null!;
        public decimal Capacidad { get; set; }
        public bool Activo { get; set; }
    }
}
