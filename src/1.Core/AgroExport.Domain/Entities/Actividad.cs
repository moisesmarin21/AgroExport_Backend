using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Actividad : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; } = true;
        public string? Descripcion { get; set; }
        public int AreaId { get; set; }
        public virtual Area Area { get; set; } = null!;
    }
}
