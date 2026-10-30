using OnEstoque.Models;

namespace OnEstoque.Services;

public static class OrdensCompraFluxo
{
    public static int StatusFinal(IEnumerable<OrdensCompraItem> itens)
    {
        var ativos = itens.Where(x => !x.Deleted).ToList();
        if (!ativos.Any(x => x.QuantidadeRecebida > 0)) return 5;
        return ativos.All(x => x.Conferido && !x.Cancelado && x.QuantidadeRecebida >= x.QuantidadeSolicitada) ? 4 : 3;
    }
}
