using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Gastos;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Services
{
    public interface IGastoService
    {
        Task<PagedResult<GastoDto>> GetAllGastosAsync(PaginationParams pagination);
        Task<GastoDto?> GetGastoByIdAsync(int id);
        Task<GastoDto> CreateGastoAsync(NewGastoDto newGastoDto);
        Task<bool> UpdateGastoAsync(int id, UpdateGastoDto updateGastoDto);
        Task<bool> DeleteGastoAsync(int id);
    }
}

