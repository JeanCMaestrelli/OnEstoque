using OnEstoque.Models;

namespace OnEstoque.Dto
{
    public class EstoqueFiliaisDTO : EstoquesFiliais
    {
        public string? Filial { get; set; }//nome fantasia da filial
        public string? Insumo { get; set; }
        public string? Unidade { get; set; }

    }
}
