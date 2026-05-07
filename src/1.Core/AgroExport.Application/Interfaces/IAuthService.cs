using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(string email, string password);
        Task<bool> ForgotPasswordAsync(string email);
        Task VerifyPasswordAsync(string email, string code);
        Task ResetPasswordAsync(string email, string newPassword);
    }
}
