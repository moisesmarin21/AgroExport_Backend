using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> GetAllAsync();
        Task<PagedResult<CategoriaDto>> GetPagedAsync(PaginationParams pagination);
        Task<CategoriaDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateCategoriaDto dto);
        Task UpdateAsync(int id, UpdateCategoriaDto dto);
        Task DeleteAsync(int id);
    }

    public interface IMaterialAlmacenService
    {
        Task<IEnumerable<MaterialAlmacenDto>> GetAllAsync();
        Task<PagedResult<MaterialAlmacenDto>> GetPagedAsync(PaginationParams pagination);
        Task<MaterialAlmacenDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateMaterialAlmacenDto dto);
        Task UpdateAsync(int id, UpdateMaterialAlmacenDto dto);
        Task DeleteAsync(int id);
    }

    public interface IActividadService
    {
        Task<IEnumerable<ActividadDto>> GetAllAsync();
        Task<PagedResult<ActividadDto>> GetPagedAsync(PaginationParams pagination);
        Task<ActividadDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateActividadDto dto);
        Task UpdateAsync(int id, UpdateActividadDto dto);
        Task DeleteAsync(int id);
    }

    public interface IEsquejeService
    {
        Task<IEnumerable<EsquejeDto>> GetAllAsync();
        Task<PagedResult<EsquejeDto>> GetPagedAsync(PaginationParams pagination);
        Task<EsquejeDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateEsquejeDto dto);
        Task UpdateAsync(int id, UpdateEsquejeDto dto);
        Task DeleteAsync(int id);
    }

    public interface IContenedorService
    {
        Task<IEnumerable<ContenedorDto>> GetAllAsync();
        Task<PagedResult<ContenedorDto>> GetPagedAsync(PaginationParams pagination);
        Task<ContenedorDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateContenedorDto dto);
        Task UpdateAsync(int id, UpdateContenedorDto dto);
        Task DeleteAsync(int id);
    }
}
