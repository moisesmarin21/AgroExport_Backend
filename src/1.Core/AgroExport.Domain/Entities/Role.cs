using Microsoft.AspNetCore.Identity;

using AgroExport.Domain.Interfaces;

namespace AgroExport.Domain.Entities
{
    public class Role : IdentityRole<int>, ISoftDeletable
    {
        public string? Descripcion { get; set; }
        public bool Activo { get; set; } = true;
        public Role() : base() { }
        public Role(string roleName) : base(roleName) { }
    }
}