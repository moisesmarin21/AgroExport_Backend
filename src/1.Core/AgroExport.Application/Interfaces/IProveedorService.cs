using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<ProveedorDto>> GetAllAsync();
        Task<PagedResult<ProveedorDto>> GetPagedAsync(PaginationParams pagination);
        Task<ProveedorDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateProveedorDto dto);
        Task UpdateAsync(int id, UpdateProveedorDto dto);
        Task DeleteAsync(int id);
    }
}
