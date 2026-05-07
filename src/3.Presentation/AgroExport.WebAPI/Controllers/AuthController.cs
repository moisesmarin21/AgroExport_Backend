using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgroExport.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            Console.WriteLine($"Email: {dto.Email}");
            Console.WriteLine($"Password: {dto.Password}");

            // Identity valida credenciales y genera el token en un solo paso
            var result = await _service.LoginAsync(dto.Email, dto.Password);

            if (result == null)
                return Unauthorized(new { message = "Credenciales incorrectas o usuario inactivo" });

            return Ok(result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var result = await _service.ForgotPasswordAsync(dto.Email);

            if (!result)
            {
                return NotFound(new { message = "El correo ingresado no está registrado en el sistema." });
            }

            return Ok(new { message = "Se ha enviado un código de verificación a su correo." });
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult>verifyPassword(VerifyPasswordDto dto)
        {
            // Identity valida el código internamente sin que tengamos que consultarlo manualmente
            await _service.VerifyPasswordAsync(
                dto.Email,
                dto.Code
            );

            return Ok(new { message = "Correo electrónico verificado exitosamente" });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            // Identity valida el código internamente sin que tengamos que consultarlo manualmente
            await _service.ResetPasswordAsync(
                dto.Email,
                dto.NewPassword
            );

            return Ok(new { message = "Contraseña actualizada correctamente" });
        }
    }
}
