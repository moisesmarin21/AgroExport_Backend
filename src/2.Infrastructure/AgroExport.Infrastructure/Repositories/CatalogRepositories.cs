using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using AgroExport.Domain.Common;
using AgroExport.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoriaRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Categoria>> GetAllAsync() => await _context.Categorias.ToListAsync();

        public async Task<PagedResult<Categoria>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Categorias.AsQueryable();
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
                query = query.Where(c => c.Nombre.ToLower().Contains(pagination.Busqueda.ToLower()));

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(c => c.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize).ToListAsync();

            return new PagedResult<Categoria> { Items = items, TotalCount = totalCount, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize };
        }

        public async Task<Categoria?> GetByIdAsync(int id) => await _context.Categorias.FindAsync(id);
        public async Task AddAsync(Categoria entity) => await _context.Categorias.AddAsync(entity);
        public void Update(Categoria entity) => _context.Categorias.Update(entity);
        public void Delete(Categoria entity) => _context.Categorias.Remove(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class MaterialAlmacenRepository : IMaterialAlmacenRepository
    {
        private readonly ApplicationDbContext _context;
        public MaterialAlmacenRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<MaterialAlmacen>> GetAllAsync() => await _context.MaterialesAlmacen.Include(e => e.Area).AsNoTracking().ToListAsync();

        public async Task<PagedResult<MaterialAlmacen>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.MaterialesAlmacen.Include(e => e.Area).AsQueryable();
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
                query = query.Where(m => m.Nombre.ToLower().Contains(pagination.Busqueda.ToLower()));

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(m => m.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize).ToListAsync();

            return new PagedResult<MaterialAlmacen> { Items = items, TotalCount = totalCount, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize };
        }

        public async Task<MaterialAlmacen?> GetByIdAsync(int id) => await _context.MaterialesAlmacen.Include(e => e.Area).FirstOrDefaultAsync(e => e.Id == id);
        public async Task AddAsync(MaterialAlmacen entity) => await _context.MaterialesAlmacen.AddAsync(entity);
        public void Update(MaterialAlmacen entity) => _context.MaterialesAlmacen.Update(entity);
        public void Delete(MaterialAlmacen entity) => _context.MaterialesAlmacen.Remove(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class ActividadRepository : IActividadRepository
    {
        private readonly ApplicationDbContext _context;
        public ActividadRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Actividad>> GetAllAsync() => await _context.Actividades.Include(e => e.Area).AsNoTracking().ToListAsync();

        public async Task<PagedResult<Actividad>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Actividades.Include(e => e.Area).AsQueryable();
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
                query = query.Where(a => a.Nombre.ToLower().Contains(pagination.Busqueda.ToLower()));

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(a => a.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize).ToListAsync();

            return new PagedResult<Actividad> { Items = items, TotalCount = totalCount, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize };
        }

        public async Task<Actividad?> GetByIdAsync(int id) => await _context.Actividades.Include(e => e.Area).FirstOrDefaultAsync(e => e.Id == id);
        public async Task AddAsync(Actividad entity) => await _context.Actividades.AddAsync(entity);
        public void Update(Actividad entity) => _context.Actividades.Update(entity);
        public void Delete(Actividad entity) => _context.Actividades.Remove(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class EsquejeRepository : IEsquejeRepository
    {
        private readonly ApplicationDbContext _context;
        public EsquejeRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Esqueje>> GetAllAsync() => await _context.Esquejes.ToListAsync();

        public async Task<PagedResult<Esqueje>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Esquejes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
                query = query.Where(e => e.Variedad.ToLower().Contains(pagination.Busqueda.ToLower()));

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(e => e.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize).ToListAsync();

            return new PagedResult<Esqueje> { Items = items, TotalCount = totalCount, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize };
        }

        public async Task<Esqueje?> GetByIdAsync(int id) => await _context.Esquejes.FindAsync(id);
        public async Task AddAsync(Esqueje entity) => await _context.Esquejes.AddAsync(entity);
        public void Update(Esqueje entity) => _context.Esquejes.Update(entity);
        public void Delete(Esqueje entity) => _context.Esquejes.Remove(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class ContenedorRepository : IContenedorRepository
    {
        private readonly ApplicationDbContext _context;
        public ContenedorRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Contenedor>> GetAllAsync() => await _context.Contenedores.ToListAsync();

        public async Task<PagedResult<Contenedor>> GetPagedAsync(PaginationParams pagination)
        {
            var query = _context.Contenedores.AsQueryable();
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
                query = query.Where(c => c.Nombre.ToLower().Contains(pagination.Busqueda.ToLower()));

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(c => c.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize).ToListAsync();

            return new PagedResult<Contenedor> { Items = items, TotalCount = totalCount, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize };
        }

        public async Task<Contenedor?> GetByIdAsync(int id) => await _context.Contenedores.FindAsync(id);
        public async Task AddAsync(Contenedor entity) => await _context.Contenedores.AddAsync(entity);
        public void Update(Contenedor entity) => _context.Contenedores.Update(entity);
        public void Delete(Contenedor entity) => _context.Contenedores.Remove(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
