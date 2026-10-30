namespace OnEstoque.Models
{
    public class AprovacaoStatus
    {
        public int Id { get; set; }
        public string? Status { get; set; } = null;

        // 1 = Pendente, 2 = Aprovado, 3 = Rejeitado
    }
}
