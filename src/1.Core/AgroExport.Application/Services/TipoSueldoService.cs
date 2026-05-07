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
    public class TipoSueldoService : ITipoSueldoService
    {
        private readonly ITipoSueldoRepository _repository;

        public TipoSueldoService(ITipoSueldoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TipoSueldoDto>> GetAllAsync()
        {
            var tipos = await _repository.GetAllAsync();
            return tipos.Select(t => new TipoSueldoDto
            {
                Id = t.Id,
                Nombre = t.Nombre,
                UnidadMedida = t.UnidadMedida,
                Descripcion = t.Descripcion,
                Activo = t.Activo
            });
        }

        public async Task<PagedResult<TipoSueldoDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<TipoSueldoDto>
            {
                Items = paged.Items.Select(t => new TipoSueldoDto
                {
                    Id = t.Id,
                    Nombre = t.Nombre,
                    UnidadMedida = t.UnidadMedida,
                    Descripcion = t.Descripcion,
                    Activo = t.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<TipoSueldoDto?> GetByIdAsync(int id)
        {
            var tipo = await _repository.GetByIdAsync(id);
            if (tipo == null) return null;

            return new TipoSueldoDto
            {
                Id = tipo.Id,
                Nombre = tipo.Nombre,
                UnidadMedida = tipo.UnidadMedida,
                Descripcion = tipo.Descripcion,
                Activo = tipo.Activo
            };
        }

        public async Task CreateAsync(CreateTipoSueldoDto dto)
        {
            var tipo = new TipoSueldo
            {
                Nombre = dto.Nombre,
                UnidadMedida = dto.UnidadMedida,
                Descripcion = dto.Descripcion,
                Activo = true
            };
            await _repository.AddAsync(tipo);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateTipoSueldoDto dto)
        {
            var tipo = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Tipo de sueldo no encontrado");

            tipo.Nombre = dto.Nombre;
            tipo.UnidadMedida = dto.UnidadMedida;
            tipo.Descripcion = dto.Descripcion;
            tipo.Activo = dto.Activo;

            _repository.Update(tipo);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tipo = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Tipo de sueldo no encontrado");

            _repository.Delete(tipo);
            await _repository.SaveChangesAsync();
        }
    }
}
