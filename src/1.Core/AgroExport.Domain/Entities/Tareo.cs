using System;
using System.Collections.Generic;

using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Tareo : ISoftDeletable
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int SupervisorId { get; set; } // Reference to User
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Aprobado
        public decimal TotalCosto { get; set; } // Calculated sum of details

        // Navigation properties
        public User? Supervisor { get; set; }
        public bool Activo { get; set; } = true;
        public ICollection<TareoDetalle> Detalles { get; set; } = new List<TareoDetalle>();
    }
}
