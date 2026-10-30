namespace OnEstoque.Models
{
    public class OrdensCompraStatus
    {
        // PK global único
        public int Id { get; set; }
        public string Status { get; set; } = null!;

        // 1 Pendente, 2 AReceber, 3 RecebidoParcial, 4 RecebidoTotal,
        // 5 CanceladoTotal. O ID 6 é legado e não encerra ordens neste fluxo.
    }
}
