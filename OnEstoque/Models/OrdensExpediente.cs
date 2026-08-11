namespace OnEstoque.Models
{
    public class OrdensExpediente
    {
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }


        public int FilialId { get; set; }
        public int OrdemExpedienteStatusId { get; set; }
        public string? Historico { get; set; }

        public ICollection<OrdensExpedienteItem> Itens { get; set; } = new List<OrdensExpedienteItem>();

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
