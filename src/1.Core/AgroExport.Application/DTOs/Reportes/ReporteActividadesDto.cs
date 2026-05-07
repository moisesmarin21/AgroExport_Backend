namespace AgroExport.Application.DTOs.Reportes
{
    public class ReporteActividadesDto
    {
        public string AreaNombre { get; set; } = string.Empty;
        public string ActividadNombre { get; set; } = string.Empty;
        public int TotalTrabajadoresInvolucrados { get; set; }
        public decimal TotalHorasInvertidas { get; set; }
        public decimal CostoManoDeObra { get; set; }
    }
}
