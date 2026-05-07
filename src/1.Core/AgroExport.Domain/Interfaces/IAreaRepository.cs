using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Domain.Interfaces
{
    public interface IAreaRepository
    {
        Task<IEnumerable<Area>> GetAllAsync();
        Task<PagedResult<Area>> GetPagedAsync(PaginationParams pagination);
        Task<Area?> GetByIdAsync(int id);
        Task AddAsync(Area area);
        void Update(Area area);
        void Delete(Area area);
        Task<bool> SaveChangesAsync();
    }
}
