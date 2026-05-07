using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Esqueje : ISoftDeletable
    {
        public int Id { get; set; }
        public string Variedad { get; set; } = null!; // Biloxi, Ventura, etc.
        public string? Origen { get; set; }
        public int DiasEnraizamiento { get; set; }
        public string? Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
