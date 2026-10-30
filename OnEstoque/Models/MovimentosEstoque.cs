namespace OnEstoque.Models
{
    public class MovimentosEstoqueDesc : MovimentosEstoque
    {
        public string? MovimentoTipo { get; set; }
        public string? Status { get; set; }
        public string? UsrAprov { get; set; }
        public string? UsrCriacao { get; set; }
        public string? FilialOrigemDestino { get; set; }
    }

    public class MovimentosEstoque
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int FilialId { get; set; }
        public int? FilialTransfId { get; set; }
        public int Codigo { get; set; }

        public int IdOC { get; set; }
        public int IdOE { get; set; }

        public int MovimentoTipoId { get; set; } // 1 = Entrada, 2 = Saída, 3 = Retorno, 4 = Ajuste, 5 = Transferência
        public string? Motivo { get; set; } = null;
        public int AprovStatusId { get; set; } = 0; // 1 = Pendente, 2 = Aprovado, 3 = Rejeitado, 4 = Aguardando, 5 = Cancelado
        public int? UsuarioAprovadorId { get; set; } = 0;

        // Controle de auditoria
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
        public bool Deleted { get; set; } = false;

    }

    public class MovimentosEstoqueItensDesc : MovimentosEstoqueItens
    {
        public string? Insumo { get; set; }
        public string? UnidadeMedida { get; set; }
        public string? Fornecedor { get; set; }
    }

    public class MovimentosEstoqueItens
    {
        public int Id { get; set; }
        public int? OrdemCompraItemId { get; set; }
        public int MovimentosEstoqueId { get; set; }
        
        public int InsumoId { get; set; }
        public int FornecedorId { get; set; }
        public int UnidadeMedidaId { get; set; }

        public decimal Quantidade { get; set; }
        public decimal QuantidadeAtual { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal CustoTotal { get; set; }

        // Controle de auditoria
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

    }

    public class MovimentosEstoqueMovimentoItem
    {
       public MovimentosEstoqueDesc MovimentosEstoque { get; set; } = new MovimentosEstoqueDesc();
       public List<MovimentosEstoqueItensDesc> Itens { get; set; } = new List<MovimentosEstoqueItensDesc>();
    }

    

}
