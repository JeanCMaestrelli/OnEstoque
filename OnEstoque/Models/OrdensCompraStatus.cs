namespace OnEstoque.Models
{
    public class OrdensCompraStatus
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }

        public string Status { get; set; } = null!;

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

        /*
        AReceber = 1,
        RecebidoParcial = 2,
        RecebidoTotal = 3,
        CanceladoTotal = 4,
        CanceladoParcial = 5
        */
    }
}
