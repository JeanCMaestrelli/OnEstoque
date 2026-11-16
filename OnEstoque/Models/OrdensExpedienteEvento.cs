namespace OnEstoque.Models;

public class OrdensExpedienteEvento
{
    public Guid Id { get; set; }
    public int TenantId { get; set; }
    public int OrdemExpedienteId { get; set; }
    public string Tipo { get; set; } = "";
    public string Hash { get; set; } = "";
    public string Dados { get; set; } = "{}";
    public string Snapshot { get; set; } = "{}";
    public string? Motivo { get; set; }
    public Guid? EstornoDeId { get; set; }
    public int? MovimentosEstoqueId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime CreatedAt { get; set; }
}
