using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Repositories
{
    public interface ILoteMicropropagacionRepository
    {
        Task<PagedResult<LoteMicropropagacion>> GetPagedAsync(PaginationParams pagination);
        Task<LoteMicropropagacion?> GetByIdAsync(int id);
        Task<LoteMicropropagacion> AddAsync(LoteMicropropagacion lote);
        Task UpdateAsync(LoteMicropropagacion lote);
        Task DeleteAsync(LoteMicropropagacion lote);
    }
}

