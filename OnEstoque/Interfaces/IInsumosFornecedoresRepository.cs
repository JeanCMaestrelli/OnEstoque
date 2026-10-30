using OnEstoque.Dto;
using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IInsumosFornecedoresRepository
    {
        Task<InsumosFornecedores?> GetByIdAsync(int tenantId, int id, int fornecedorID);
        Task<IEnumerable<InsumosFornecedoresDTO>> GetForncecedoresByInsumoIdAsync(int tenantId, int insumoId);
        Task<IEnumerable<InsumosFornecedoresDTO>> GetByTenantAsync(int tenantId, int fornecedorID);
        Task AddAsync(InsumosFornecedores insumoFornecedor);
        Task UpdateAsync(InsumosFornecedores insumoFornecedor);
        Task RemoveAsync(InsumosFornecedores insumoFornecedor);
    }

}
