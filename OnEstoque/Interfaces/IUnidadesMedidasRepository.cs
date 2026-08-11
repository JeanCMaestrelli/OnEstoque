using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IUnidadesMedidasRepository
    {
        Task<UnidadesMedidas?> GetByIdAsync(int tenantId, int id);
        Task<IEnumerable<UnidadesMedidas>> GetByTenantAsync(int tenantId);
        Task AddAsync(UnidadesMedidas unidadeMedida);
        Task UpdateAsync(UnidadesMedidas unidadeMedida);
        Task RemoveAsync(UnidadesMedidas unidadeMedida);
    }

}
