using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IPerfisRepository
    {
        Task<Perfis?> GetByIdAsync(int tenantId, int id);
        Task<IEnumerable<Perfis>> GetByTenantAsync(int tenantId);
        Task AddAsync(Perfis perfil);
        Task UpdateAsync(Perfis perfil);
        Task RemoveAsync(Perfis perfil);
    }

}
