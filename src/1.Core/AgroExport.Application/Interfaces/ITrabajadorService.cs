using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface ITrabajadorService
    {
        Task<IEnumerable<TrabajadorDto>> GetAllAsync();
        Task<PagedResult<TrabajadorDto>> GetAllAsync(PaginationParams pagination);
        Task<TrabajadorDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateTrabajadorDto dto);
        Task UpdateAsync(int id, UpdateTrabajadorDto dto);
        Task DeleteAsync(int id);
    }
}

