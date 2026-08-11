namespace OnEstoque.Models
{
    public class Registers
    {
        public int TenantId { get; set; }   // PK obrigatória

        // Dados principais
        public string? Cnpj { get; set; }
        public string? RazaoSocial { get; set; }
        public string? NomeFantasia { get; set; }

        // Endereço
        public string? Cep { get; set; } = null!;
        public string? Rua { get; set; } = null!;
        public string? Numero { get; set; } = null!;
        public string? Bairro { get; set; } = null!;
        public string? Cidade { get; set; } = null!;
        public string? Estado { get; set; } = null!;
        public string? Complemento { get; set; } = null!;

        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Celular { get; set; }
        public string? Senha { get; set; }

        // Auditoria
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public bool IsAccepted { get; set; } = true;
        public DateTime AcceptedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
        public bool Deleted { get; set; } = false;
    }
}
