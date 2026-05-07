using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Domain.Interfaces
{
    public interface ITipoSueldoRepository
    {
        Task<IEnumerable<TipoSueldo>> GetAllAsync();
        Task<PagedResult<TipoSueldo>> GetPagedAsync(PaginationParams pagination);
        Task<TipoSueldo?> GetByIdAsync(int id);
        Task AddAsync(TipoSueldo tipoSueldo);
        void Update(TipoSueldo tipoSueldo);
        void Delete(TipoSueldo tipoSueldo);
        Task<bool> SaveChangesAsync();
    }
}
