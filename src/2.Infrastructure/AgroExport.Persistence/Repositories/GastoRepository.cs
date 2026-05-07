using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Domain.Entities;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Persistence.Repositories
{
    public class GastoRepository : IGastoRepository
    {
        private readonly ApplicationDbContext _context;

        public GastoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Gasto>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.Proveedor)
                .Where(g => g.Activo)
                .AsQueryable();

            // Apply Filters
            if (pagination.FechaInicio.HasValue)
                query = query.Where(g => g.Fecha.Date >= pagination.FechaInicio.Value.Date);

            if (pagination.FechaFin.HasValue)
                query = query.Where(g => g.Fecha.Date <= pagination.FechaFin.Value.Date);

            if (pagination.CategoriaId.HasValue && pagination.CategoriaId.Value > 0)
                query = query.Where(g => g.CategoriaId == pagination.CategoriaId.Value);

            if (pagination.ProveedorId.HasValue && pagination.ProveedorId.Value > 0)
                query = query.Where(g => g.ProveedorId == pagination.ProveedorId.Value);

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(g => g.Descripcion.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(g => g.Fecha)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<Gasto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<Gasto?> GetByIdAsync(int id)
        {
            return await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.Proveedor)
                .FirstOrDefaultAsync(g => g.Id == id && g.Activo);
        }

        public async Task<Gasto> AddAsync(Gasto gasto)
        {
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
            return gasto;
        }

        public async Task UpdateAsync(Gasto gasto)
        {
            _context.Gastos.Update(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Gasto gasto)
        {
            // Soft delete
            gasto.Activo = false;
            _context.Gastos.Update(gasto);
            await _context.SaveChangesAsync();
        }
    }
}
