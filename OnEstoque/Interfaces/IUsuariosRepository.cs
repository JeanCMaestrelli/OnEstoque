using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IUsuariosRepository
    {
        Task<List<Usuarios>?> GetAllUsuarios(int TenantId);
        Task<Usuarios?> GetByIdAsync(int TenantId, int id);
        Task<IEnumerable<Usuarios>> SearchByNameAsync(int TenantId, string term);
        Task<Usuarios?> GetByLoginAsync(int TenantId, string login);
        Task<Usuarios?> GetByNameAsync(int empresaId, string nome);
        Task AddAsync(Usuarios usuario);
        Task UpdateAsync(Usuarios usuario);
        Task RemoveAsync(Usuarios? Usuario);
        Task<bool> ExistsByLoginAsync(int TenantId, string login);
        Task<bool> ExistsByNameAsync(int TenantId, string nome);
    }
}
