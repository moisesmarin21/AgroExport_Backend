using System.ComponentModel.DataAnnotations;

namespace AgroExport.Application.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Usuario { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public bool Activo { get; set; }
    }

    public class CreateUserDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string Usuario { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "El rol es obligatorio")]
        public string Rol { get; set; } = null!;
    }

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string Usuario { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = null!;

        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        public string Rol { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
