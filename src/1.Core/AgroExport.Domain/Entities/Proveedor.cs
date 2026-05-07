using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Proveedor : ISoftDeletable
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
        public bool Activo { get; set; } = true;

    }
}
