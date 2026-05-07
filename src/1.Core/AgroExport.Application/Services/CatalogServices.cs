using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AgroExport.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;
        public CategoriaService(ICategoriaRepository repository) => _repository = repository;

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new CategoriaDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion,
                Activo = e.Activo
            });
        }

        public async Task<PagedResult<CategoriaDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<CategoriaDto>
            {
                Items = paged.Items.Select(e => new CategoriaDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Descripcion = e.Descripcion,
                    Activo = e.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<CategoriaDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return new CategoriaDto { Id = e.Id, Nombre = e.Nombre, Descripcion = e.Descripcion, Activo = e.Activo };
        }

        public async Task CreateAsync(CreateCategoriaDto dto)
        {
            var entity = new Categoria { Nombre = dto.Nombre, Descripcion = dto.Descripcion, Activo = true };
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateCategoriaDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new Exception("Recurso no encontrado");
            entity.Nombre = dto.Nombre; entity.Descripcion = dto.Descripcion; entity.Activo = dto.Activo;
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null) { _repository.Delete(entity); await _repository.SaveChangesAsync(); }
        }
    }

    public class MaterialAlmacenService : IMaterialAlmacenService
    {
        private readonly IMaterialAlmacenRepository _repository;
        public MaterialAlmacenService(IMaterialAlmacenRepository repository) => _repository = repository;

        public async Task<IEnumerable<MaterialAlmacenDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new MaterialAlmacenDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion,
                AreaId = e.AreaId,
                AreaNombre = e.Area?.Nombre ?? "N/A",
                UnidadMedida = e.UnidadMedida,
                Stock = e.Stock,
                Activo = e.Activo
            });
        }

        public async Task<PagedResult<MaterialAlmacenDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<MaterialAlmacenDto>
            {
                Items = paged.Items.Select(e => new MaterialAlmacenDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Descripcion = e.Descripcion,
                    AreaId = e.AreaId,
                    AreaNombre = e.Area?.Nombre ?? "N/A",
                    UnidadMedida = e.UnidadMedida,
                    Stock = e.Stock,
                    Activo = e.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<MaterialAlmacenDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return new MaterialAlmacenDto { Id = e.Id, Nombre = e.Nombre, Descripcion = e.Descripcion, AreaId = e.AreaId, AreaNombre = e.Area?.Nombre ?? "N/A", UnidadMedida = e.UnidadMedida, Stock = e.Stock, Activo = e.Activo };
        }

        public async Task CreateAsync(CreateMaterialAlmacenDto dto)
        {
            var entity = new MaterialAlmacen { Nombre = dto.Nombre, Descripcion = dto.Descripcion, AreaId = dto.AreaId, UnidadMedida = dto.UnidadMedida, Stock = dto.Stock, Activo = true };
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateMaterialAlmacenDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new Exception("Material no encontrado");
            entity.Nombre = dto.Nombre; entity.Descripcion = dto.Descripcion; entity.AreaId = dto.AreaId; entity.UnidadMedida = dto.UnidadMedida; entity.Stock = dto.Stock; entity.Activo = dto.Activo;
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null) { _repository.Delete(entity); await _repository.SaveChangesAsync(); }
        }
    }

    public class ActividadService : IActividadService
    {
        private readonly IActividadRepository _repository;
        public ActividadService(IActividadRepository repository) => _repository = repository;

        public async Task<IEnumerable<ActividadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new ActividadDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion,
                AreaId = e.AreaId,
                AreaNombre = e.Area?.Nombre ?? "N/A",
                Activo = e.Activo
            });
        }

        public async Task<PagedResult<ActividadDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<ActividadDto>
            {
                Items = paged.Items.Select(e => new ActividadDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Descripcion = e.Descripcion,
                    AreaId = e.AreaId,
                    AreaNombre = e.Area?.Nombre ?? "N/A",
                    Activo = e.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<ActividadDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return new ActividadDto { Id = e.Id, Nombre = e.Nombre, Descripcion = e.Descripcion, AreaId = e.AreaId, AreaNombre = e.Area?.Nombre ?? "N/A", Activo = e.Activo };
        }

        public async Task CreateAsync(CreateActividadDto dto)
        {
            var entity = new Actividad { Nombre = dto.Nombre, Descripcion = dto.Descripcion, AreaId = dto.AreaId, Activo = true };
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateActividadDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new Exception("Actividad no encontrada");
            entity.Nombre = dto.Nombre; entity.Descripcion = dto.Descripcion; entity.AreaId = dto.AreaId; entity.Activo = dto.Activo;
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null) { _repository.Delete(entity); await _repository.SaveChangesAsync(); }
        }
    }

    public class EsquejeService : IEsquejeService
    {
        private readonly IEsquejeRepository _repository;
        public EsquejeService(IEsquejeRepository repository) => _repository = repository;

        public async Task<IEnumerable<EsquejeDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new EsquejeDto
            {
                Id = e.Id,
                Variedad = e.Variedad,
                Origen = e.Origen,
                Descripcion = e.Descripcion,
                Activo = e.Activo
            });
        }

        public async Task<PagedResult<EsquejeDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<EsquejeDto>
            {
                Items = paged.Items.Select(e => new EsquejeDto
                {
                    Id = e.Id,
                    Variedad = e.Variedad,
                    Origen = e.Origen,
                    Descripcion = e.Descripcion,
                    Activo = e.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<EsquejeDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return new EsquejeDto { Id = e.Id, Variedad = e.Variedad, Origen = e.Origen, Descripcion = e.Descripcion, Activo = e.Activo };
        }

        public async Task CreateAsync(CreateEsquejeDto dto)
        {
            var entity = new Esqueje { Variedad = dto.Variedad, Origen = dto.Origen, Descripcion = dto.Descripcion, Activo = true };
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateEsquejeDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new Exception("Esqueje no encontrado");
            entity.Variedad = dto.Variedad; entity.Origen = dto.Origen; entity.Descripcion = dto.Descripcion; entity.Activo = dto.Activo;
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null) { _repository.Delete(entity); await _repository.SaveChangesAsync(); }
        }
    }

    public class ContenedorService : IContenedorService
    {
        private readonly IContenedorRepository _repository;
        public ContenedorService(IContenedorRepository repository) => _repository = repository;

        public async Task<IEnumerable<ContenedorDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new ContenedorDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Material = e.Material,
                TipoUso = e.TipoUso,
                Capacidad = e.Capacidad,
                Activo = e.Activo
            });
        }

        public async Task<PagedResult<ContenedorDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<ContenedorDto>
            {
                Items = paged.Items.Select(e => new ContenedorDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Material = e.Material,
                    TipoUso = e.TipoUso,
                    Capacidad = e.Capacidad,
                    Activo = e.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<ContenedorDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return new ContenedorDto { Id = e.Id, Nombre = e.Nombre, Material = e.Material, TipoUso = e.TipoUso, Capacidad = e.Capacidad, Activo = e.Activo };
        }

        public async Task CreateAsync(CreateContenedorDto dto)
        {
            var entity = new Contenedor { Nombre = dto.Nombre, Material = dto.Material, TipoUso = dto.TipoUso, Capacidad = dto.Capacidad, Activo = true };
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateContenedorDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new Exception("Contenedor no encontrado");
            entity.Nombre = dto.Nombre; entity.Material = dto.Material; entity.TipoUso = dto.TipoUso; entity.Capacidad = dto.Capacidad; entity.Activo = dto.Activo;
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null) { _repository.Delete(entity); await _repository.SaveChangesAsync(); }
        }
    }
}
