using OnEstoque.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IInsumosRepository
    {
        Task<Insumos?> GetByIdAsync(int tenantId, int id);
        Task<IEnumerable<Insumos>> GetByTenantAsync(int tenantId);
        Task AddAsync(Insumos insumo);
        Task UpdateAsync(Insumos insumo);
        Task RemoveAsync(Insumos insumo);
    }

}
