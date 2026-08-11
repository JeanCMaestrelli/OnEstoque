namespace OnEstoque.Models
{
    public class Permissoes
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }
        
        public int TelaId { get; set; }//FK para a tabela de telas
        public int IdPerfil { get; set; }//FK para a tabela de perfis
        public string? CodTela { get; set; }//FK para a tabela de telas
        public bool Ler { get; set; } = false;
        public bool Salvar { get; set; } = false;
        public bool Editar { get; set; } = false;
        public bool Excluir { get; set; } = false;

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
