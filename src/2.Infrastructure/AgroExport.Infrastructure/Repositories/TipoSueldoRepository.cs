using AgroExport.Domain.Common;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Infrastructure.Repositories
{
    public class TipoSueldoRepository : ITipoSueldoRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoSueldoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TipoSueldo>> GetAllAsync()
            => await _context.TiposSueldo.ToListAsync();

        public async Task<PagedResult<TipoSueldo>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.TiposSueldo.AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(t => t.Nombre.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Nombre)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<TipoSueldo>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<TipoSueldo?> GetByIdAsync(int id)
            => await _context.TiposSueldo.FindAsync(id);

        public async Task AddAsync(TipoSueldo tipoSueldo)
            => await _context.TiposSueldo.AddAsync(tipoSueldo);

        public void Update(TipoSueldo tipoSueldo)
            => _context.TiposSueldo.Update(tipoSueldo);

        public void Delete(TipoSueldo tipoSueldo)
            => _context.TiposSueldo.Remove(tipoSueldo);

        public async Task<bool> SaveChangesAsync()
            => await _context.SaveChangesAsync() > 0;
    }
}
