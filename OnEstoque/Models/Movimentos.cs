namespace OnEstoque.Models
{
    public class Movimentos
    {
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }


        public int FilialId { get; set; }
        public int UsuarioId { get; set; }
        public int InsumoId { get; set; }
        public int MovimentoTipoId { get; set; }

        public decimal Quantidade { get; set; }
        public DateTime DataHora { get; set; }
        public string Origem { get; set; } = null!; // ex: OrdemCompra:123, OrdemExpediente:456

        // valores financeiros opcionais
        public decimal? PrecoUnitario { get; set; }
        public decimal? CustoTotal { get; set; }
    }

}
