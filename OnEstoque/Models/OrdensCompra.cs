namespace OnEstoque.Models
{
    public class OrdensCompra
    {
        public int Id { get; set; }

        // Identificador do Tenant
        public int TenantId { get; set; }

        // Identificador sequencial por Tenant (1..N)
        public int Codigo { get; set; }



        public int FilialId { get; set; }
        public int FornecedorId { get; set; }
        public int OrdemCompraStatusId { get; set; }
        public string? Historico { get; set; }
        public string? Observacao { get; set; }
        public int Versao { get; set; } = 1;
        public DateTime? AprovadoAt { get; set; }
        public int? AprovadoBy { get; set; }
        public DateTime? FechadoAt { get; set; }
        public int? FechadoBy { get; set; }

        public ICollection<OrdensCompraItem> Itens { get; set; } = new List<OrdensCompraItem>();

        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        public bool Deleted { get; set; } = false;
    }
}
