namespace OnEstoque.Models
{
    public class Filiais
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }

        public string? Cnpj { get; set; } = null!;
        public string? NomeFantasia { get; set; } = null!;
        public string? RazaoSocial { get; set; } = null!;

        public bool Matriz { get; set; } = false;

        public string? Cep { get; set; } = null!;
        public string? Rua { get; set; } = null!;
        public string? Numero { get; set; } = null!;
        public string? Bairro { get; set; } = null!;
        public string? Cidade { get; set; } = null!;
        public string? Estado { get; set; } = null!;
        public string? Complemento { get; set; } = null!;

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
