using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface ITipoSueldoService
    {
        Task<IEnumerable<TipoSueldoDto>> GetAllAsync();
        Task<PagedResult<TipoSueldoDto>> GetPagedAsync(PaginationParams pagination);
        Task<TipoSueldoDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateTipoSueldoDto dto);
        Task UpdateAsync(int id, UpdateTipoSueldoDto dto);
        Task DeleteAsync(int id);
    }
}
