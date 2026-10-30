using OnEstoque.Dto;
using OnEstoque.Services;

namespace OnEstoque.Interfaces;

public interface IOrdensCompraRepository
{
    Task<object> GetOpcoesAsync(OrdemCompraAcesso acesso);
    Task<object> GetInsumosAsync(OrdemCompraAcesso acesso, int filialId, int fornecedorId);
    Task<object> GetListaAsync(OrdemCompraAcesso acesso, int filialId, int page, int pageSize, int? statusId, bool incluirExcluidas = false);
    Task<object> GetAsync(OrdemCompraAcesso acesso, int id, bool incluirExcluidas = false);
    Task<int> SalvarAsync(OrdemCompraAcesso acesso, int? id, OrdemCompraSalvarRequest request);
    Task AprovarAsync(OrdemCompraAcesso acesso, int id, OrdemCompraAcaoRequest request);
    Task ReceberAsync(OrdemCompraAcesso acesso, int id, OrdemCompraReceberRequest request);
    Task EncerrarAsync(OrdemCompraAcesso acesso, int id, OrdemCompraAcaoRequest request, bool cancelar);
    Task ExcluirAsync(OrdemCompraAcesso acesso, int id, OrdemCompraAcaoRequest request);
}
