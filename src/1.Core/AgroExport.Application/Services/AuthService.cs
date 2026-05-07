using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly IPasswordResetCodeRepository _resetRepository;

        public AuthService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            IEmailService emailService,
            IPasswordResetCodeRepository resetRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = configuration;
            _emailService = emailService;
            _resetRepository = resetRepository;
        }

        public async Task<LoginResponseDto?> LoginAsync(string email, string password)
        {
            Console.WriteLine($"[AUTH LOG] Buscando al usuario con email o username: {email}");

            // Intentar buscar por Email primero
            var user = await _userManager.FindByEmailAsync(email);
            
            // Si no se encuentra por Email, intentar buscar por UserName
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(email);
            }

            if (user == null)
            {
                Console.WriteLine($"[AUTH LOG] Error: Usuario no encontrado.");
                return null;
            }

            if (!user.Activo)
            {
                Console.WriteLine($"[AUTH LOG] Error: Usuario inactivo.");
                return null;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

            if (!result.Succeeded)
            {
                return null;
            }

            var token = await GenerateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            return new LoginResponseDto
            {
                Token = token,
                User = new UserDetailsDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Usuario = user.UserName,
                    Roles = roles.ToList()
                }
            };
        }

        // ================= OTP GENERATOR =================

        private string GenerateVerificationCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        // ================= FORGOT PASSWORD =================

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return false;

            var code = GenerateVerificationCode();

            var resetCode = new PasswordResetCode
            {
                Email = email,
                Code = code,
                Expiration = DateTime.UtcNow.AddMinutes(10),
                Used = false
            };

            await _resetRepository.AddAsync(resetCode);
            await _resetRepository.SaveAsync();

            await _emailService.SendAsync(
                email,
                "Código de recuperación de contraseña",
                $@"CONSORCIO NEW DE LUZ

                Tu código de verificación es:

                🔐 {code}

                Este código expirará en 10 minutos.

                Si no solicitaste este cambio, ignora este correo."
            );

            return true;
        }

        // ================= RESET PASSWORD =================

        public async Task VerifyPasswordAsync(string email, string code)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            var resetCode = await _resetRepository.GetValidCodeAsync(email, code);

            if (resetCode == null)
                throw new Exception("Código inválido");

            if (resetCode.Expiration < DateTime.UtcNow)
                throw new Exception("El código ha expirado");

            // marcamos como verificado pero aún no usado
            resetCode.Verified = true;

            await _resetRepository.SaveAsync();
        }

        public async Task ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            var resetCode = await _resetRepository.GetLastVerifiedCodeAsync(email);

            if (resetCode == null)
                throw new Exception("Primero debe verificar el código");

            if (resetCode.Expiration < DateTime.UtcNow)
                throw new Exception("El código ha expirado");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
                throw new Exception("No se pudo actualizar la contraseña");

            resetCode.Used = true;

            await _resetRepository.SaveAsync();
        }

        // ================= JWT TOKEN =================

        private async Task<string> GenerateToken(User user)
        {
            var jwt = _config.GetSection("Jwt");

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? user.Email ?? "Desconocido"),
                new Claim(ClaimTypes.Email, user.Email!)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)
            );

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(int.Parse(jwt["ExpireMinutes"]!)),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
