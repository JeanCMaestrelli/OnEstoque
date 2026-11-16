using System.ComponentModel.DataAnnotations;
namespace OnEstoque.Dto;

public class SecaoSalvarRequest
{
    public int FilialId { get; set; }
    [Required, StringLength(120)]
    public string Descricao { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
public class ExpedienteItemRequest
{
    public int SecaoId { get; set; }
    public int InsumoId { get; set; }
    public decimal Quantidade { get; set; }
}
public class ExpedienteConferenciaItem
{
    public int ItemId { get; set; }
    public decimal? Devolucao { get; set; }
    public decimal? Permanencia { get; set; }
    public decimal? Perda { get; set; }
    [StringLength(1000)]
    public string? Motivo { get; set; }
}
public class ExpedienteRequest
{
    public Guid OperacaoId { get; set; }
    public int Versao { get; set; }
    public int FilialId { get; set; }
    [StringLength(2000)]
    public string? Observacao { get; set; }
    [StringLength(1000)]
    public string? Motivo { get; set; }
    public int SecaoId { get; set; }
    public int? DestinoSecaoId { get; set; }
    public int InsumoId { get; set; }
    public decimal Quantidade { get; set; }
    public Guid? EventoId { get; set; }
    public string? Local { get; set; }
    [Required, MaxLength(500)]
    public List<ExpedienteItemRequest> Itens { get; set; } = new();
    [Required, MaxLength(500)]
    public List<ExpedienteConferenciaItem> Conferencia { get; set; } = new();
}
