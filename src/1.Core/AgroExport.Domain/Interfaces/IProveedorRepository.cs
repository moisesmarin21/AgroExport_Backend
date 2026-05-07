using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Domain.Interfaces
{
    public interface IProveedorRepository
    {
        Task<IEnumerable<Proveedor>> GetAllAsync();
        Task<PagedResult<Proveedor>> GetPagedAsync(PaginationParams pagination);
        Task<Proveedor?> GetByIdAsync(int id);
        Task AddAsync(Proveedor proveedor);
        void Update(Proveedor proveedor);
        void Delete(Proveedor proveedor);
        Task<bool> SaveChangesAsync();
    }
}
