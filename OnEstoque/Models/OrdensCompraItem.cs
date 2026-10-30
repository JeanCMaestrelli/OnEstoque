namespace OnEstoque.Models
{
    public class OrdensCompraItem
    {
        // PK global único
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }


        public int OrdemCompraId { get; set; }
        public int InsumoId { get; set; }
        public decimal QuantidadeSolicitada { get; set; }
        public decimal QuantidadeRecebida { get; set; }
        public decimal PrecoUnitario { get; set; }
        public bool Conferido { get; set; } = false;
        public bool Cancelado { get; set; }
        public DateTime? ConferidoAt { get; set; }
        public int? ConferidoBy { get; set; }
        public string? Observacao { get; set; }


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
