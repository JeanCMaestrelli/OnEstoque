namespace OnEstoque.Services;

public static class EstoqueIndicador
{
    public static int Calcular(decimal quantidade, decimal minimo, decimal ideal)
    {
        if (quantidade > minimo && quantidade < ideal) return 2;
        if (quantidade <= minimo) return 3;
        return 1;
    }
}
