using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface IAreaService
    {
        Task<IEnumerable<AreaDto>> GetAllAsync();
        Task<PagedResult<AreaDto>> GetPagedAsync(PaginationParams pagination);
        Task<AreaDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateAreaDto dto);
        Task UpdateAsync(int id, UpdateAreaDto dto);
        Task DeleteAsync(int id);
    }
}
