using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Repositories
{
    public interface IMovimientoAlmacenRepository
    {
        Task<PagedResult<MovimientoAlmacen>> GetPagedAsync(PaginationParams pagination);
        Task<MovimientoAlmacen?> GetByIdAsync(int id);
        Task<MovimientoAlmacen> AddAsync(MovimientoAlmacen movimiento);
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}

