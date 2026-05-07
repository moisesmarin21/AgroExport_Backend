using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Categoria : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}

