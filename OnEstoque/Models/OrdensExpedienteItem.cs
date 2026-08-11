namespace OnEstoque.Models
{
    public class OrdensExpedienteItem
    {
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }

        public int OrdemExpedienteId { get; set; }
        public int InsumoId { get; set; }
        public decimal Quantidade { get; set; }
        public int? UsuarioInclusaoId { get; set; }
        public bool ConfirmadoPorGestor { get; set; } = false;
        public DateTime? DataConfirmacao { get; set; }


        // Auditoria mínima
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
