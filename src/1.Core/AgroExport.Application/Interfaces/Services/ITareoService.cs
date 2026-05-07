using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Services
{
    public interface ITareoService
    {
        Task<PagedResult<TareoDto>> GetAllTareosAsync(PaginationParams pagination);
        Task<TareoDto?> GetTareoByIdAsync(int id);
        Task<TareoDto> CreateTareoAsync(NewTareoDto tareoDto);
        Task<bool> UpdateTareoEstadoAsync(int id, string estado);
        Task<bool> UpdateTareoAsync(int id, NewTareoDto tareoDto);
        Task<bool> DeleteTareoAsync(int id);
    }
}

