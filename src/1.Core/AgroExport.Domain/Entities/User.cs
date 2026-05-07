using Microsoft.AspNetCore.Identity;
using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    // Heredamos de IdentityUser<int> para mantener tus IDs como números enteros
    public class User : IdentityUser<int>, ISoftDeletable
    {
        // PROPIEDADES ELIMINADAS (Identity ya las tiene):
        // - Id, Usuario (UserName), Email, PasswordHash
        // - Rol (Ahora se maneja por relaciones)
        // - ResetPasswordToken (Identity tiene su propio sistema de tokens)

        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}