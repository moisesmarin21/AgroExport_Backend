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
    public class AreaService : IAreaService
    {
        private readonly IAreaRepository _repository;

        public AreaService(IAreaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AreaDto>> GetAllAsync()
        {
            var areas = await _repository.GetAllAsync();
            return areas.Select(a => new AreaDto
            {
                Id = a.Id,
                Nombre = a.Nombre,
                Descripcion = a.Descripcion,
                Activo = a.Activo
            });
        }

        public async Task<PagedResult<AreaDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            return new PagedResult<AreaDto>
            {
                Items = paged.Items.Select(a => new AreaDto
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                    Descripcion = a.Descripcion,
                    Activo = a.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<AreaDto?> GetByIdAsync(int id)
        {
            var area = await _repository.GetByIdAsync(id);
            if (area == null) return null;

            return new AreaDto
            {
                Id = area.Id,
                Nombre = area.Nombre,
                Descripcion = area.Descripcion,
                Activo = area.Activo
            };
        }

        public async Task CreateAsync(CreateAreaDto dto)
        {
            var area = new Area
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activo = true
            };
            await _repository.AddAsync(area);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateAreaDto dto)
        {
            var area = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Área no encontrada");

            area.Nombre = dto.Nombre;
            area.Descripcion = dto.Descripcion;
            area.Activo = dto.Activo;

            _repository.Update(area);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var area = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Área no encontrada");

            _repository.Delete(area);
            await _repository.SaveChangesAsync();
        }
    }
}
