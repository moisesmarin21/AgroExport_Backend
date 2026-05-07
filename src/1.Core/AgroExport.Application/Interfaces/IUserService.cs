using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;

namespace AgroExport.Application.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<UserDto>> GetAllAsync(PaginationParams pagination);
        Task<UserDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateUserDto dto);
        Task UpdateAsync(int id, UpdateUserDto dto);
        Task DeleteAsync(int id);
    }
}

