namespace OnEstoque.Models
{
    public class InsumosFornecedores
    {
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }


        public int InsumoId { get; set; }
        public int FornecedorId { get; set; }
        public decimal Custo { get; set; }


        // Controle de auditoria
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }


        // Soft delete / status
        public bool IsActive { get; set; } = true;
        public bool Deleted { get; set; } = false;
    }
}
