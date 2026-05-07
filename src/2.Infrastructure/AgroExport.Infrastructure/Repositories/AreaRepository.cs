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
    public class AreaRepository : IAreaRepository
    {
        private readonly ApplicationDbContext _context;

        public AreaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Area>> GetAllAsync()
            => await _context.Areas.ToListAsync();

        public async Task<PagedResult<Area>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Areas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(a => a.Nombre.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(a => a.Nombre)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<Area>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<Area?> GetByIdAsync(int id)
            => await _context.Areas.FindAsync(id);

        public async Task AddAsync(Area area)
            => await _context.Areas.AddAsync(area);

        public void Update(Area area)
            => _context.Areas.Update(area);

        public void Delete(Area area)
            => _context.Areas.Remove(area);

        public async Task<bool> SaveChangesAsync()
            => await _context.SaveChangesAsync() > 0;
    }
}
