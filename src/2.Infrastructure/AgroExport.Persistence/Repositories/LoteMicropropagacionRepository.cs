using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Persistence.Repositories
{
    public class LoteMicropropagacionRepository : ILoteMicropropagacionRepository
    {
        private readonly ApplicationDbContext _context;

        public LoteMicropropagacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<LoteMicropropagacion>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.LotesMicropropagacion
                .Include(l => l.Esqueje)
                .Include(l => l.Contenedor)
                .Where(l => l.Activo)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(pagination.Estado)) // Utilizando Estado para representar Fase
            {
                query = query.Where(l => l.Fase == pagination.Estado);
            }

            if (pagination.FechaInicio.HasValue)
            {
                query = query.Where(l => l.FechaInicio.Date >= pagination.FechaInicio.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(l => l.Esqueje!.Variedad.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(l => l.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<LoteMicropropagacion>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<LoteMicropropagacion?> GetByIdAsync(int id)
        {
            return await _context.LotesMicropropagacion
                .Include(l => l.Esqueje)
                .Include(l => l.Contenedor)
                .FirstOrDefaultAsync(l => l.Id == id && l.Activo);
        }

        public async Task<LoteMicropropagacion> AddAsync(LoteMicropropagacion lote)
        {
            _context.LotesMicropropagacion.Add(lote);
            await _context.SaveChangesAsync();
            return lote;
        }

        public async Task UpdateAsync(LoteMicropropagacion lote)
        {
            _context.LotesMicropropagacion.Update(lote);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(LoteMicropropagacion lote)
        {
            // Soft delete
            lote.Activo = false;
            _context.LotesMicropropagacion.Update(lote);
            await _context.SaveChangesAsync();
        }
    }
}
