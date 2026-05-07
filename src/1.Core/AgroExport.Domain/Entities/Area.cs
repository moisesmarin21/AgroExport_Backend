using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Area : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public bool Activo { get; set; } = true;

        // Propiedad de navegación
        public ICollection<Trabajador> Trabajadores { get; set; } = new List<Trabajador>();
    }
}
