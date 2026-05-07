using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AgroExport.Application.Services
{
    public class TrabajadorService : ITrabajadorService
    {
        private readonly ITrabajadorRepository _repository;

        public TrabajadorService(ITrabajadorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TrabajadorDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(t => new TrabajadorDto
            {
                Id = t.Id,
                Nombres = t.Nombres,
                Apellidos = t.Apellidos,
                Dni = t.Dni,
                Celular = t.Celular,
                Cargo = t.Cargo,
                CondicionTrabajo = t.CondicionTrabajo,
                Direccion = t.Direccion,
                EmailPersonal = t.EmailPersonal,
                FechaIngreso = t.FechaIngreso,
                FechaNacimiento = t.FechaNacimiento,
                AreaId = t.AreaId,
                AreaNombre = t.Area?.Nombre ?? "N/A",
                UserId = t.UserId,
                UserName = t.User?.UserName,
                Activo = t.Activo
            });
        }

        public async Task<PagedResult<TrabajadorDto>> GetAllAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);
            
            return new PagedResult<TrabajadorDto>
            {
                Items = paged.Items.Select(t => new TrabajadorDto
                {
                    Id = t.Id,
                    Nombres = t.Nombres,
                    Apellidos = t.Apellidos,
                    Dni = t.Dni,
                    Celular = t.Celular,
                    Cargo = t.Cargo,
                    CondicionTrabajo = t.CondicionTrabajo,
                    Direccion = t.Direccion,
                    EmailPersonal = t.EmailPersonal,
                    FechaIngreso = t.FechaIngreso,
                    FechaNacimiento = t.FechaNacimiento,
                    AreaId = t.AreaId,
                    AreaNombre = t.Area?.Nombre ?? "N/A",
                    UserId = t.UserId,
                    UserName = t.User?.UserName,
                    Activo = t.Activo
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<TrabajadorDto?> GetByIdAsync(int id)
        {
            var trabajador = await _repository.GetByIdAsync(id);
            if (trabajador == null) return null;

            return new TrabajadorDto
            {
                Id = trabajador.Id,
                Nombres = trabajador.Nombres,
                Apellidos = trabajador.Apellidos,
                Dni = trabajador.Dni,
                Celular = trabajador.Celular,
                Cargo = trabajador.Cargo,
                CondicionTrabajo = trabajador.CondicionTrabajo,
                Direccion = trabajador.Direccion,
                EmailPersonal = trabajador.EmailPersonal,
                FechaIngreso = trabajador.FechaIngreso,
                FechaNacimiento = trabajador.FechaNacimiento,
                AreaId = trabajador.AreaId,
                AreaNombre = trabajador.Area?.Nombre ?? "N/A",
                UserId = trabajador.UserId,
                UserName = trabajador.User?.UserName,
                Activo = trabajador.Activo
            };
        }

        public async Task CreateAsync(CreateTrabajadorDto dto)
        {
            var trabajador = new Trabajador
            {
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Dni = dto.Dni,
                Celular = dto.Celular,
                Cargo = dto.Cargo,
                CondicionTrabajo = dto.CondicionTrabajo,
                Direccion = dto.Direccion,
                EmailPersonal = dto.EmailPersonal,
                FechaIngreso = dto.FechaIngreso,
                FechaNacimiento = dto.FechaNacimiento,
                AreaId = dto.AreaId,
                UserId = dto.UserId,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };
            await _repository.AddAsync(trabajador);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateTrabajadorDto dto)
        {
            var trabajador = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Trabajador no encontrado");

            trabajador.Nombres = dto.Nombres;
            trabajador.Apellidos = dto.Apellidos;
            trabajador.Dni = dto.Dni;
            trabajador.Celular = dto.Celular;
            trabajador.Cargo = dto.Cargo;
            trabajador.CondicionTrabajo = dto.CondicionTrabajo;
            trabajador.Direccion = dto.Direccion;
            trabajador.EmailPersonal = dto.EmailPersonal;
            trabajador.FechaIngreso = dto.FechaIngreso;
            trabajador.FechaNacimiento = dto.FechaNacimiento;
            trabajador.AreaId = dto.AreaId;
            trabajador.UserId = dto.UserId;
            trabajador.Activo = dto.Activo;

            _repository.Update(trabajador);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var trabajador = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Trabajador no encontrado");

            _repository.Delete(trabajador);
            await _repository.SaveChangesAsync();
        }
    }
}
