using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AgroExport.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<Role> _roleManager;

        public RoleService(RoleManager<Role> roleManager)
        {
            _roleManager = roleManager;
        }

        public Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = _roleManager.Roles.ToList();
            var dtos = roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Nombre = r.Name!
            });
            return Task.FromResult<IEnumerable<RoleDto>>(dtos);
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return null;

            return new RoleDto
            {
                Id = role.Id,
                Nombre = role.Name!
            };
        }

        public async Task CreateAsync(CreateRoleDto dto)
        {
            var roleExists = await _roleManager.RoleExistsAsync(dto.Nombre);
            if (roleExists) throw new Exception("El rol ya existe");

            var result = await _roleManager.CreateAsync(new Role(dto.Nombre));
            if (!result.Succeeded)
                throw new Exception($"Error al crear rol: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        public async Task UpdateAsync(int id, UpdateRoleDto dto)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString())
                ?? throw new Exception("Rol no encontrado");

            // Si el nombre cambió, validamos que no exista otro
            if (role.Name != dto.Nombre)
            {
                var roleExists = await _roleManager.RoleExistsAsync(dto.Nombre);
                if (roleExists) throw new Exception("Ya existe un rol con ese nombre");
            }

            role.Name = dto.Nombre;
            // Para mantener consistencia con el Normalizer de Identity
            role.NormalizedName = role.Name.ToUpper();

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
                throw new Exception($"Error al actualizar rol: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString())
                ?? throw new Exception("Rol no encontrado");

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                throw new Exception($"Error al eliminar rol: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}

