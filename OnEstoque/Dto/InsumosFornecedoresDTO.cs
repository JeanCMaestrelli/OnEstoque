using OnEstoque.Models;

namespace OnEstoque.Dto
{
    public class InsumosFornecedoresDTO : InsumosFornecedores
    {
        public string? Insumo { get; set; }
        public string? Unidade { get; set; }
        public string? Fornecedor { get; set; }

    }
}
