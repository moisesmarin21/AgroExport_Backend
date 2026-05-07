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
    public class TareoRepository : ITareoRepository
    {
        private readonly ApplicationDbContext _context;

        public TareoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Tareo>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Tareos
                .Include(t => t.Supervisor)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Trabajador)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Area)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Actividad)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.TipoSueldo)
                .Where(t => t.Activo)
                .AsQueryable();

            // Apply Filters
            if (pagination.FechaInicio.HasValue)
                query = query.Where(t => t.Fecha.Date >= pagination.FechaInicio.Value.Date);

            if (pagination.FechaFin.HasValue)
                query = query.Where(t => t.Fecha.Date <= pagination.FechaFin.Value.Date);

            if (!string.IsNullOrWhiteSpace(pagination.Estado))
                query = query.Where(t => t.Estado == pagination.Estado);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<Tareo>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<Tareo?> GetByIdAsync(int id)
        {
            return await _context.Tareos
                .Include(t => t.Supervisor)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Trabajador)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Area)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Actividad)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.TipoSueldo)
                .FirstOrDefaultAsync(t => t.Id == id && t.Activo);
        }

        public async Task<Tareo> AddAsync(Tareo tareo)
        {
            await _context.Tareos.AddAsync(tareo);
            await _context.SaveChangesAsync();
            return tareo;
        }

        public async Task UpdateAsync(Tareo tareo)
        {
            _context.Entry(tareo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Tareo tareo)
        {
            tareo.Activo = false;
            foreach (var detalle in tareo.Detalles)
            {
                detalle.Activo = false;
            }
            _context.Tareos.Update(tareo);
            await _context.SaveChangesAsync();
        }
    }
}
