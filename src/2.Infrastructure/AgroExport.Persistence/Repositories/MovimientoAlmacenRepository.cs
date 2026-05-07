using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Domain.Entities;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Persistence.Repositories
{
    public class MovimientoAlmacenRepository : IMovimientoAlmacenRepository
    {
        private readonly ApplicationDbContext _context;

        public MovimientoAlmacenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<MovimientoAlmacen>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.MovimientosAlmacen
                .Include(m => m.MaterialAlmacen)
                .Include(m => m.Area)
                .Include(m => m.Usuario)
                .Where(m => m.Activo)
                .AsQueryable();

            // Apply Filters
            if (pagination.FechaInicio.HasValue)
                query = query.Where(m => m.Fecha.Date >= pagination.FechaInicio.Value.Date);

            if (pagination.FechaFin.HasValue)
                query = query.Where(m => m.Fecha.Date <= pagination.FechaFin.Value.Date);

            if (!string.IsNullOrWhiteSpace(pagination.TipoMovimiento) && pagination.TipoMovimiento.ToLower() != "todos")
                query = query.Where(m => m.TipoMovimiento == pagination.TipoMovimiento);

            if (pagination.AreaId.HasValue && pagination.AreaId.Value > 0)
                query = query.Where(m => m.AreaId == pagination.AreaId.Value);

            if (pagination.MaterialId.HasValue && pagination.MaterialId.Value > 0)
                query = query.Where(m => m.MaterialAlmacenId == pagination.MaterialId.Value);

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(m => m.MaterialAlmacen!.Nombre.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(m => m.Fecha)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<MovimientoAlmacen>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<MovimientoAlmacen?> GetByIdAsync(int id)
        {
            return await _context.MovimientosAlmacen
                .Include(m => m.MaterialAlmacen)
                .Include(m => m.Area)
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id && m.Activo);
        }

        public async Task<MovimientoAlmacen> AddAsync(MovimientoAlmacen movimiento)
        {
            _context.MovimientosAlmacen.Add(movimiento);
            await _context.SaveChangesAsync();
            return movimiento;
        }

        public async Task BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_context.Database.CurrentTransaction != null)
                await _context.Database.CurrentTransaction.CommitAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            if (_context.Database.CurrentTransaction != null)
                await _context.Database.CurrentTransaction.RollbackAsync();
        }
    }
}
