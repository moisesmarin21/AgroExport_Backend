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
    public class TrabajadorRepository : ITrabajadorRepository
    {
        private readonly ApplicationDbContext _context;

        public TrabajadorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trabajador>> GetAllAsync()
        {
            return await _context.Trabajadores
                .Include(t => t.Area)
                .Include(t => t.User)
                .Where(t => t.Activo)
                .ToListAsync();
        }

        public async Task<PagedResult<Trabajador>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Trabajadores
                .Include(t => t.Area)
                .Include(t => t.User)
                .Where(t => t.Activo)
                .AsQueryable();

            // Apply Filters (Search by name or DNI)
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(t => 
                    t.Nombres.ToLower().Contains(term) || 
                    t.Apellidos.ToLower().Contains(term) ||
                    t.Dni.Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Apellidos)
                .ThenBy(t => t.Nombres)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<Trabajador>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<Trabajador?> GetByIdAsync(int id)
            => await _context.Trabajadores
                .Include(t => t.Area)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(Trabajador trabajador)
            => await _context.Trabajadores.AddAsync(trabajador);

        public void Update(Trabajador trabajador)
            => _context.Trabajadores.Update(trabajador);

        public void Delete(Trabajador trabajador)
            => _context.Trabajadores.Remove(trabajador);

        public async Task<bool> SaveChangesAsync()
            => await _context.SaveChangesAsync() > 0;
    }
}
