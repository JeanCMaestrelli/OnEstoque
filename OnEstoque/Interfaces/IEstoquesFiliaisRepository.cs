using OnEstoque.Dto;
using OnEstoque.Models;
using OnEstoque.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IEstoquesFiliaisRepository
    {
        Task<EstoquesFiliais?> GetByIdAsync(int tenantId, int id);

        //Task<IEnumerable<EstoqueFiliaisDTO>> GetByTenantAsync(int tenantId,int filialId);

        Task<PagedResult<EstoqueFiliaisDTO>> GetByTenantAsync(int tenantId, int filialId, int page, int pageSize, int? statusId = null);
        Task<IEnumerable<EstoqueStatus>> GetStatusEstoque(int tenantId);
        Task AddAsync(EstoquesFiliais estoquesFiliais);
        Task UpdateAsync(EstoquesFiliais estoquesFiliais);
        Task RemoveAsync(EstoquesFiliais estoquesFiliais);
    }

}
