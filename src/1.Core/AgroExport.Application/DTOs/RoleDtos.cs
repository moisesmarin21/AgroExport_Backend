namespace AgroExport.Application.DTOs
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }

    public class CreateRoleDto
    {
        public string Nombre { get; set; } = null!;
    }

    public class UpdateRoleDto
    {
        public string Nombre { get; set; } = null!;
    }
}
