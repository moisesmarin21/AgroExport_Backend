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
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly ApplicationDbContext _context;

        public ProveedorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Proveedor>> GetAllAsync()
            => await _context.Proveedores.ToListAsync();

        public async Task<PagedResult<Proveedor>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Proveedores.AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(p => 
                    p.RazonSocial.ToLower().Contains(term) || 
                    (p.Ruc != null && p.Ruc.Contains(term)));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.RazonSocial)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<Proveedor>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<Proveedor?> GetByIdAsync(int id)
            => await _context.Proveedores.FindAsync(id);

        public async Task AddAsync(Proveedor proveedor)
            => await _context.Proveedores.AddAsync(proveedor);

        public void Update(Proveedor proveedor)
            => _context.Proveedores.Update(proveedor);


        public void Delete(Proveedor proveedor)
            => _context.Proveedores.Remove(proveedor);

        public async Task<bool> SaveChangesAsync()
            => await _context.SaveChangesAsync() > 0;
    }
}
