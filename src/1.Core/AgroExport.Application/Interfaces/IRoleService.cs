using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;

namespace AgroExport.Application.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateRoleDto dto);
        Task UpdateAsync(int id, UpdateRoleDto dto);
        Task DeleteAsync(int id);
    }
}

