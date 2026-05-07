namespace AgroExport.Application.DTOs
{
    public class LoginResponseDto
    {
        public required string Token { get; set; }
        public required UserDetailsDto User { get; set; }
    }

    public class UserDetailsDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Usuario { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
