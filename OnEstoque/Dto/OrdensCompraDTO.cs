using System.ComponentModel.DataAnnotations;

namespace OnEstoque.Dto;

public sealed class OrdemCompraSalvarRequest
{
    [Range(1, int.MaxValue)] public int FilialId { get; set; }
    [Range(1, int.MaxValue)] public int FornecedorId { get; set; }
    [MaxLength(2000)] public string? Observacao { get; set; }
    public int Versao { get; set; }
    [MinLength(1), MaxLength(300)] public List<OrdemCompraItemRequest> Itens { get; set; } = new();
}

public sealed class OrdemCompraItemRequest
{
    [Range(1, int.MaxValue)] public int InsumoId { get; set; }
    public decimal QuantidadeSolicitada { get; set; }
    public decimal PrecoUnitario { get; set; }
}

public sealed class OrdemCompraAcaoRequest
{
    [Range(1, int.MaxValue)] public int Versao { get; set; }
    [MaxLength(2000)] public string? Motivo { get; set; }
}

public sealed class OrdemCompraReceberRequest
{
    public Guid SessaoId { get; set; }
    [Range(1, int.MaxValue)] public int Versao { get; set; }
    [MinLength(1), MaxLength(300)] public List<OrdemCompraConferenciaRequest> Itens { get; set; } = new();
}

public sealed class OrdemCompraConferenciaRequest
{
    [Range(1, int.MaxValue)] public int Id { get; set; }
    public decimal? QuantidadeRecebida { get; set; }
    public bool Cancelado { get; set; }
    [MaxLength(2000)] public string? Observacao { get; set; }
}
