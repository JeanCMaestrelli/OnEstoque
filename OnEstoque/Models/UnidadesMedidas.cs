namespace OnEstoque.Models
{
    public class UnidadesMedidas
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }

        public string UnMedida { get; set; } = null!; // ex: KG, G, L, UN
        public string Descricao { get; set; } = null!;
        public decimal FatorBase { get; set; } = 1; // para conversões (ex: 1 kg = 1000 g => fator 1000)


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
