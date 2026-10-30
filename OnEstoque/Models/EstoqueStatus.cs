namespace OnEstoque.Models
{
    public class EstoqueStatus
    {
        // PK global único
        public int Id { get; set; }
        public string Status { get; set; } = null!;

        /*
        Ideal = 1,
        Atenção = 2,
        Crítico = 3
        */
    }
}
