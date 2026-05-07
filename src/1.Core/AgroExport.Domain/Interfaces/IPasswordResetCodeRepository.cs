using AgroExport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgroExport.Domain.Interfaces
{
    public interface IPasswordResetCodeRepository
    {
        Task AddAsync(PasswordResetCode code);
        Task<PasswordResetCode?> GetLastVerifiedCodeAsync(string email);
        Task<PasswordResetCode?> GetValidCodeAsync(string email, string code);
        Task SaveAsync();
    }
}