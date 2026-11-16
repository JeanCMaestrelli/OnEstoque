namespace OnEstoque.Models;

public class SecoesHistorico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int TenantId { get; set; }
    public int SecaoId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Snapshot { get; set; } = "{}";
}
