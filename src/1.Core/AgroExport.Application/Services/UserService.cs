using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AgroExport.Application.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        public UserService(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<PagedResult<UserDto>> GetAllAsync(PaginationParams pagination)
        {
            var query = _userManager.Users.AsQueryable();

            // Apply Filters
            if (!string.IsNullOrWhiteSpace(pagination.Busqueda))
            {
                var term = pagination.Busqueda.ToLower();
                query = query.Where(u => u.UserName!.ToLower().Contains(term) || u.Email!.ToLower().Contains(term));
            }

            var totalCount = query.Count();

            var users = query
                .OrderBy(u => u.UserName)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToList();

            var userDtos = new List<UserDto>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userDtos.Add(new UserDto
                {
                    Id = u.Id,
                    Usuario = u.UserName!,
                    Email = u.Email!,
                    Activo = u.Activo,
                    Rol = roles.FirstOrDefault() ?? ""
                });
            }

            return new PagedResult<UserDto>
            {
                Items = userDtos,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Usuario = user.UserName!,
                Email = user.Email!,
                Activo = user.Activo,
                Rol = roles.FirstOrDefault() ?? ""
            };
        }

        public async Task CreateAsync(CreateUserDto dto)
        {
            var user = new User
            {
                UserName = dto.Usuario,
                Email = dto.Email,
                Activo = true,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new Exception($"Error al crear usuario: {string.Join(", ", result.Errors.Select(e => e.Description))}");

            if (!string.IsNullOrEmpty(dto.Rol))
            {
                var roleExists = await _roleManager.RoleExistsAsync(dto.Rol);
                if (roleExists) await _userManager.AddToRoleAsync(user, dto.Rol);
                else throw new Exception("El rol especificado no existe");
            }
        }

        public async Task UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString())
                ?? throw new Exception("Usuario no encontrado");

            user.UserName = dto.Usuario;
            user.Email = dto.Email;
            user.Activo = dto.Activo;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                await _userManager.ResetPasswordAsync(user, token, dto.Password);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception($"Error al actualizar usuario: {string.Join(", ", result.Errors.Select(e => e.Description))}");

            // Actualizar rol
            if (!string.IsNullOrEmpty(dto.Rol))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                var roleExists = await _roleManager.RoleExistsAsync(dto.Rol);
                if (roleExists) await _userManager.AddToRoleAsync(user, dto.Rol);
                else throw new Exception("El rol especificado no existe");
            }
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString())
                ?? throw new Exception("Usuario no encontrado");

            user.Activo = false;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new Exception($"Error al eliminar usuario (desactivar): {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}
