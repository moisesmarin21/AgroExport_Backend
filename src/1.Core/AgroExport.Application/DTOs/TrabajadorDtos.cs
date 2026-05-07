using System;
using System.ComponentModel.DataAnnotations;

namespace AgroExport.Application.DTOs
{
    public class TrabajadorDto
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Dni { get; set; } = null!;
        public string? Celular { get; set; }

        public string? Cargo { get; set; }
        public string? CondicionTrabajo { get; set; }
        public string? Direccion { get; set; }
        public string? EmailPersonal { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        public int AreaId { get; set; }
        public string AreaNombre { get; set; } = null!;
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateTrabajadorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellidos { get; set; } = null!;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos numéricos")]
        public string Dni { get; set; } = null!;

        [Phone(ErrorMessage = "Formato de celular inválido")]
        public string? Celular { get; set; }

        public string? Cargo { get; set; }
        public string? CondicionTrabajo { get; set; }
        public string? Direccion { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
        public string? EmailPersonal { get; set; }

        public DateTime? FechaIngreso { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        [Required]
        public int AreaId { get; set; }
        public int? UserId { get; set; }
    }

    public class UpdateTrabajadorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellidos { get; set; } = null!;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos numéricos")]
        public string Dni { get; set; } = null!;

        [Phone(ErrorMessage = "Formato de celular inválido")]
        public string? Celular { get; set; }

        public string? Cargo { get; set; }
        public string? CondicionTrabajo { get; set; }
        public string? Direccion { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
        public string? EmailPersonal { get; set; }

        public DateTime? FechaIngreso { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        [Required]
        public int AreaId { get; set; }
        public int? UserId { get; set; }
        public bool Activo { get; set; }
    }
}
