using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IEstoquesFiliaisRepository
    {
        Task<EstoquesFiliais?> GetByIdAsync(int tenantId, int id);
        Task<IEnumerable<EstoquesFiliais>> GetByTenantAsync(int tenantId,int filialId);
        Task AddAsync(EstoquesFiliais estoquesFiliais);
        Task UpdateAsync(EstoquesFiliais estoquesFiliais);
        Task RemoveAsync(EstoquesFiliais estoquesFiliais);
    }

}
