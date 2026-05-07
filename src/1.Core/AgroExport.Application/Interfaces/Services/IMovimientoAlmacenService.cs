using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Almacen;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Services
{
    public interface IMovimientoAlmacenService
    {
        Task<PagedResult<MovimientoAlmacenDto>> GetAllMovimientosAsync(PaginationParams pagination);
        Task<MovimientoAlmacenDto?> GetMovimientoByIdAsync(int id);
        Task<MovimientoAlmacenDto?> CreateMovimientoAsync(NewMovimientoAlmacenDto newMovimientoDto);
    }
}

