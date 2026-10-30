namespace OnEstoque.Models
{
    public class OrdensExpedienteStatus
    {
        // PK global único
        public int Id { get; set; }
        public string Status { get; set; } = null!;

        /*
        EmAbertura = 1,
        Aberto = 2,
        Fechado = 3
        */
    }
}
