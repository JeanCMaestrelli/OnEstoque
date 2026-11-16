using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IPermissoesRepository
    {
        Task<Permissoes?> GetByIdAsync(int tenantId, int id);
        Task<Permissoes?> GetByCodTelaAsync(int tenantId, int perfilId, string codTela);
        Task<IEnumerable<Permissoes>> GetByPerfilAsync(int tenantId, int perfilId);
        Task<bool> ReferenciasValidasAsync(int tenantId, int perfilId, int telaId, string codTela);
        Task AddAsync(Permissoes permissao);
        Task UpdateAsync(Permissoes permissao);
        Task RemoveAsync(Permissoes permissao);
    }

}
