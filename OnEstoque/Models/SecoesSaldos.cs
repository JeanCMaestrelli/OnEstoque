namespace OnEstoque.Models;

public class SecoesSaldos
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int FilialId { get; set; }
    public int SecaoId { get; set; }
    public int InsumoId { get; set; }
    public decimal Quantidade { get; set; }
    public decimal CustoMedio { get; set; }
}
