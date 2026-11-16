namespace OnEstoque.Models;

public class OrdensExpedienteSecao
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int OrdemExpedienteId { get; set; }
    public int SecaoId { get; set; }
    public bool Conferida { get; set; }
    public DateTime? ConferidaAt { get; set; }
    public int? ConferidaBy { get; set; }
}
