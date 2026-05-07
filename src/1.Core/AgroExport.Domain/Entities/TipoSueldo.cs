using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class TipoSueldo : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string UnidadMedida { get; set; } = null!; // Horas, Días, Kilos, Jabas
        public string? Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
