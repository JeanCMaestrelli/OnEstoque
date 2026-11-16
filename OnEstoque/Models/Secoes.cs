namespace OnEstoque.Models;

public class Secoes
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int Codigo { get; set; }
    public int FilialId { get; set; }
    public string Descricao { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public bool Deleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
