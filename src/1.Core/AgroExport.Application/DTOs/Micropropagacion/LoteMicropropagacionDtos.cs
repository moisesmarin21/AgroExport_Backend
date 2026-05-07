using System;

namespace AgroExport.Application.DTOs.Micropropagacion
{
    public class LoteMicropropagacionDto
    {
        public int Id { get; set; }
        public string CodigoLote { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public int EsquejeId { get; set; }
        public string EsquejeVariedad { get; set; } = string.Empty;
        public int ContenedorId { get; set; }
        public string ContenedorNombre { get; set; } = string.Empty;
        public string Fase { get; set; } = string.Empty;
        public string MedioCultivo { get; set; } = string.Empty;
        public int CantidadInicial { get; set; }
        public bool Activo { get; set; }
    }

    public class NewLoteMicropropagacionDto
    {
        public string CodigoLote { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; } = DateTime.Now;
        public int EsquejeId { get; set; }
        public int ContenedorId { get; set; }
        public string Fase { get; set; } = "Establecimiento";
        public string MedioCultivo { get; set; } = string.Empty;
        public int CantidadInicial { get; set; }
    }

    public class UpdateLoteMicropropagacionDto
    {
        public string CodigoLote { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public int EsquejeId { get; set; }
        public int ContenedorId { get; set; }
        public string Fase { get; set; } = string.Empty;
        public string MedioCultivo { get; set; } = string.Empty;
        public int CantidadInicial { get; set; }
        public bool Activo { get; set; }
    }
}
