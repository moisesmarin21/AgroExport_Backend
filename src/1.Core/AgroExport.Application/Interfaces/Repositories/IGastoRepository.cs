using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Repositories
{
    public interface IGastoRepository
    {
        Task<PagedResult<Gasto>> GetPagedAsync(PaginationParams pagination);
        Task<Gasto?> GetByIdAsync(int id);
        Task<Gasto> AddAsync(Gasto gasto);
        Task UpdateAsync(Gasto gasto);
        Task DeleteAsync(Gasto gasto);
    }
}

