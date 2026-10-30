namespace OnEstoque.Models
{
    public class MovimentosTipos
    {
        public int Id { get; set; }
        public string Movimento { get; set; } = null!;

        // 1 = Entrada, 2 = Saída, 3 = Retorno, 4 = Ajuste, 5 = Transferência
    }
}
