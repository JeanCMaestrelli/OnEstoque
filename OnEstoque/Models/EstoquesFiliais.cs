namespace OnEstoque.Models
{
    public class EstoquesFiliais
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }



        public int FilialId { get; set; }
        public int InsumoId { get; set; }
        public int EstoqueStatusId { get; set; }
        public decimal QuantidadeAtual { get; set; }
        public decimal CustoMedio { get; set; }
        public decimal CustoTotal { get; set; }
        public decimal EstoqueMinimo { get; set; }
        public decimal EstoqueIdeal { get; set; }



        // Auditoria
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }


        public int? DeletedBy { get; set; }
        public bool IsActive { get; set; } = true;
        public bool Deleted { get; set; } = false;
    }
}
