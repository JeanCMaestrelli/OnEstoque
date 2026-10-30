namespace OnEstoque.Dto
{
    //DTO especifico para lookup de insumos
    public class InsumoLookupDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int Codigo { get; set; }
        public string? Insumo { get; set; }
        public int UnidadeId { get; set; }
        public string? Unidade { get; set; }
        public decimal QuantidadeAtual { get; set; }
        public decimal CustoMedio { get; set; }
        public decimal CustoTotal { get; set; }
    }
}
