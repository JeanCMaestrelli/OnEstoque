namespace OnEstoque.Models;

public class OrdensExpediente
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int Codigo { get; set; }
    public int FilialId { get; set; }
    public int OrdemExpedienteStatusId { get; set; } = 1;
    public int Versao { get; set; } = 1;
    public string? Observacao { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
    public DateTime? AprovadoAt { get; set; }
    public int? AprovadoBy { get; set; }
    public DateTime? FechadoAt { get; set; }
    public int? FechadoBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public bool Deleted { get; set; }
    public ICollection<OrdensExpedienteItem> Itens { get; set; } = new List<OrdensExpedienteItem>();
}
