using AgroExport.Domain.Entities;
using AgroExport.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroExport.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<PagedResult<User>> GetPagedAsync(PaginationParams pagination);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task UpdateAsync(User user);    //UPDATE PARA RECUPERAR CONTRASEÑA
        Task AddAsync(User user);
        void Update(User user);
        void Delete(User user);
        Task<bool> SaveChangesAsync();
    }
}