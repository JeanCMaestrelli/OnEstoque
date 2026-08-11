using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IFornecedoresRepository
    {
        Task<Fornecedores?> GetByIdAsync(int tenantId, int id);
        Task<IEnumerable<Fornecedores>> GetByTenantAsync(int tenantId);
        Task AddAsync(Fornecedores fornecedor);
        Task UpdateAsync(Fornecedores fornecedor);
        Task RemoveAsync(Fornecedores fornecedor);
    }

}
