namespace OnEstoque.Models;

public class OrdensExpedienteItem
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int OrdemExpedienteId { get; set; }
    public int SecaoId { get; set; }
    public int InsumoId { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal Solicitado { get; set; }
    public decimal Atendido { get; set; }
    public decimal Falta { get; set; }
    public decimal Abastecimentos { get; set; }
    public decimal TransferenciasRecebidas { get; set; }
    public decimal TransferenciasEnviadas { get; set; }
    public decimal Devolucoes { get; set; }
    public decimal Perdas { get; set; }
    public decimal Ajustes { get; set; }
    public decimal? DevolucaoFinal { get; set; }
    public decimal? Permanencia { get; set; }
    public decimal? PerdaFinal { get; set; }
    public string? MotivoPerdaFinal { get; set; }
    public decimal? Consumo { get; set; }
    public decimal CustoMedio { get; set; }
}
