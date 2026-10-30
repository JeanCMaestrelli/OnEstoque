namespace OnEstoque.Models;

public class OrdensCompraHistorico
{
    public Guid Id { get; set; }
    public int TenantId { get; set; }
    public int OrdemCompraId { get; set; }
    public string Acao { get; set; } = null!;
    public string Snapshot { get; set; } = null!;
    public string? RequestHash { get; set; }
    public int? MovimentosEstoqueId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
}
