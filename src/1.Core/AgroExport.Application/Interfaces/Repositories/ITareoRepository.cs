using AgroExport.Domain.Entities;
using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Repositories
{
    public interface ITareoRepository
    {
        Task<PagedResult<Tareo>> GetPagedAsync(PaginationParams pagination);
        Task<Tareo?> GetByIdAsync(int id);
        Task<Tareo> AddAsync(Tareo tareo);
        Task UpdateAsync(Tareo tareo);
        Task DeleteAsync(Tareo tareo);
    }
}

