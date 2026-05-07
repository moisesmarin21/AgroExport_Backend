using System;
using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class LoteMicropropagacion : ISoftDeletable
    {
        public int Id { get; set; }
        public string CodigoLote { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        
        public int EsquejeId { get; set; }
        public Esqueje? Esqueje { get; set; }
        
        public int ContenedorId { get; set; }
        public Contenedor? Contenedor { get; set; }
        
        public string Fase { get; set; } = "Establecimiento"; // Establecimiento, Multiplicacion, Enraizamiento, Aclimatacion
        public string MedioCultivo { get; set; } = string.Empty;
        
        public int CantidadInicial { get; set; }
        public bool Activo { get; set; } = true;
    }
}
