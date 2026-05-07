using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;

namespace AgroExport.Domain.Interfaces
{
    public interface ITrabajadorRepository
    {
        Task<IEnumerable<Trabajador>> GetAllAsync();
        Task<PagedResult<Trabajador>> GetPagedAsync(PaginationParams pagination);
        Task<Trabajador?> GetByIdAsync(int id);
        Task AddAsync(Trabajador trabajador);
        void Update(Trabajador trabajador);
        void Delete(Trabajador trabajador);
        Task<bool> SaveChangesAsync();
    }
}
