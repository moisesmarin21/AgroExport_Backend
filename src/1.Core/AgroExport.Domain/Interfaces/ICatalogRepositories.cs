using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;

namespace AgroExport.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<PagedResult<Categoria>> GetPagedAsync(PaginationParams pagination);
        Task<Categoria?> GetByIdAsync(int id);
        Task AddAsync(Categoria entity);
        void Update(Categoria entity);
        void Delete(Categoria entity);
        Task SaveChangesAsync();
    }

    public interface IMaterialAlmacenRepository
    {
        Task<IEnumerable<MaterialAlmacen>> GetAllAsync();
        Task<PagedResult<MaterialAlmacen>> GetPagedAsync(PaginationParams pagination);
        Task<MaterialAlmacen?> GetByIdAsync(int id);
        Task AddAsync(MaterialAlmacen entity);
        void Update(MaterialAlmacen entity);
        void Delete(MaterialAlmacen entity);
        Task SaveChangesAsync();
    }

    public interface IActividadRepository
    {
        Task<IEnumerable<Actividad>> GetAllAsync();
        Task<PagedResult<Actividad>> GetPagedAsync(PaginationParams pagination);
        Task<Actividad?> GetByIdAsync(int id);
        Task AddAsync(Actividad entity);
        void Update(Actividad entity);
        void Delete(Actividad entity);
        Task SaveChangesAsync();
    }

    public interface IEsquejeRepository
    {
        Task<IEnumerable<Esqueje>> GetAllAsync();
        Task<PagedResult<Esqueje>> GetPagedAsync(PaginationParams pagination);
        Task<Esqueje?> GetByIdAsync(int id);
        Task AddAsync(Esqueje entity);
        void Update(Esqueje entity);
        void Delete(Esqueje entity);
        Task SaveChangesAsync();
    }

    public interface IContenedorRepository
    {
        Task<IEnumerable<Contenedor>> GetAllAsync();
        Task<PagedResult<Contenedor>> GetPagedAsync(PaginationParams pagination);
        Task<Contenedor?> GetByIdAsync(int id);
        Task AddAsync(Contenedor entity);
        void Update(Contenedor entity);
        void Delete(Contenedor entity);
        Task SaveChangesAsync();
    }
}

