namespace OnEstoque.Models
{
    public class LoginDTO
    {
        public int TenantId { get; set; }
        public string? Login { get; set; } = string.Empty;
        public string? Senha { get; set; } = null!; // armazenar hash
    }
}
