using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IFiliaisRepository
    {
        Task<Filiais?> GetByIdAsync(int tenantId,int id);
        Task<Filiais?> GetByCnpjAsync(int tenantId, string cnpj);
        Task<Filiais?> GetByMatrizAsync(int tenantId);
        Task<IEnumerable<Filiais>> GetAllByTenantAsync(int tenantId);
        Task AddAsync(Filiais filial);
        Task UpdateAsync(Filiais filial);
        Task RemoveAsync(Filiais filial);
    }
}
