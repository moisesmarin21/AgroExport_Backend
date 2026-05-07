using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Micropropagacion;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Services
{
    public interface ILoteMicropropagacionService
    {
        Task<PagedResult<LoteMicropropagacionDto>> GetAllLotesAsync(PaginationParams pagination);
        Task<LoteMicropropagacionDto?> GetLoteByIdAsync(int id);
        Task<LoteMicropropagacionDto> CreateLoteAsync(NewLoteMicropropagacionDto newLoteDto);
        Task<bool> UpdateLoteAsync(int id, UpdateLoteMicropropagacionDto updateLoteDto);
        Task<bool> DeleteLoteAsync(int id);
    }
}

