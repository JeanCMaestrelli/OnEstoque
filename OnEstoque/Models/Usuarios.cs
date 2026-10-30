namespace OnEstoque.Models
{
    public class Usuarios
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }

        public int? FilialId { get; set; }
        public int PerfilId { get; set; }
        public string? Nome { get; set; } = string.Empty;
        public string? Login { get; set; } = string.Empty;
        public string? Senha { get; set; } = null!; // armazenar hash
        public bool AprovaES { get; set; } = false;
        public bool AprovaOC { get; set; } = false;
        public bool AprovaOE { get; set; } = false;
        public bool VerOutrasFiliais { get; set; } = false;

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
