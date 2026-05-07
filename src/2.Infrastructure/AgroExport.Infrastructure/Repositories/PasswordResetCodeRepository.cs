using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using AgroExport.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AgroExport.Infrastructure.Repositories
{
    public class PasswordResetCodeRepository : IPasswordResetCodeRepository
    {
        private readonly ApplicationDbContext _context;

        public async Task<PasswordResetCode?> GetLastVerifiedCodeAsync(string email)
        {
            return await _context.PasswordResetCodes
                .Where(x => x.Email == email && x.Verified && !x.Used)
                .OrderByDescending(x => x.Expiration)
                .FirstOrDefaultAsync();
        }

        public PasswordResetCodeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PasswordResetCode code)
        {
            await _context.PasswordResetCodes.AddAsync(code);
        }

        public async Task<PasswordResetCode?> GetValidCodeAsync(string email, string code)
        {
            return await _context.PasswordResetCodes
                .Where(x => x.Email == email && x.Code == code && !x.Used)
                .OrderByDescending(x => x.Expiration)
                .FirstOrDefaultAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}