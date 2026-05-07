using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgroExport.Application.DTOs
{
    public class ProveedorDto
    {
        public int Id { get; set; }
        public string Responsable { get; set; } = null!;
        public string Ruc { get; set; } = null!;
        public string NroCuenta { get; set; } = null!;
        public string RazonSocial { get; set; } = null!;
        public string Banco { get; set; } = null!;
        public string Ggngln { get; set; } = null!;
        public string Clp { get; set; } = null!;
        public string Estado { get; set; } = null!;
    }

    public class CreateProveedorDto
    {
        [Required(ErrorMessage = "El responsable es obligatorio")]
        public string Responsable { get; set; } = null!;

        [Required(ErrorMessage = "El RUC es obligatorio")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "El RUC debe tener 11 dígitos numéricos")]
        public string Ruc { get; set; } = null!;

        public string NroCuenta { get; set; } = null!;

        [Required(ErrorMessage = "La razón social es obligatoria")]
        public string RazonSocial { get; set; } = null!;

        public string Banco { get; set; } = null!;
        public string Ggngln { get; set; } = null!;
        public string Clp { get; set; } = null!;
        public string Estado { get; set; } = null!;
    }

    public class UpdateProveedorDto
    {
        [Required(ErrorMessage = "El responsable es obligatorio")]
        public string Responsable { get; set; } = null!;

        [Required(ErrorMessage = "El RUC es obligatorio")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "El RUC debe tener 11 dígitos numéricos")]
        public string Ruc { get; set; } = null!;

        public string NroCuenta { get; set; } = null!;

        [Required(ErrorMessage = "La razón social es obligatoria")]
        public string RazonSocial { get; set; } = null!;

        public string Banco { get; set; } = null!;
        public string Ggngln { get; set; } = null!;
        public string Clp { get; set; } = null!;
        public string Estado { get; set; } = null!;
    }
}
