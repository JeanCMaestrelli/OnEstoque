using OnEstoque.Dto;
using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IMovimentosEstoqueRepository
    {
        Task<MovimentosEstoque?> GetByIdAsync(int tenantId, int id);
        Task<PagedResult<MovimentosEstoqueDesc>> GetMovimentosAsync(int tenantId, int filialId, int page, int pageSize, int? statusId = null, int? codigo = null);
        Task<IEnumerable<InsumoLookupDTO>> GetInsumosLookupAsync(int tenantId, int filialId);
        Task<IEnumerable<MovimentosTipos>> GetMovimentosTiposAsync();
        Task<IEnumerable<MovimentosEstoqueItensDesc>> GetItensMovimentosAsync(int TenantId, int MovimentosEstoqueId);
        Task<ResponseDto> AprovarMovimentoAsync(int tenantId, int usuarioId, int id, int aprovado, string? motivo);
        Task<ResponseDto<int>> AddAsync(MovimentosEstoqueDTO movimentosEstoque);
        Task<ResponseDto> Saida(MovimentosEstoque movimento);
        Task<ResponseDto> Entrada(MovimentosEstoque movimento);
        Task UpdateAsync(MovimentosEstoqueDTO movimentosEstoque);
        Task RemoveAsync(MovimentosEstoque movimentosEstoque);
    }

}
