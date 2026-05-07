using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Contenedor : ISoftDeletable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!; // Maceta N2, Bandeja multicelda, etc.
        public string Material { get; set; } = null!;
        public string TipoUso { get; set; } = null!; // Laboratorio, Vivero
        public decimal Capacidad { get; set; } // Litros, Nro. Celdas
        public bool Activo { get; set; } = true;
    }
}
