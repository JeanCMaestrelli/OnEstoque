using OnEstoque.Models;
using System.Threading.Tasks;

namespace OnEstoque.Interfaces
{
    public interface IRegistersRepository
    {
        Task<Registers?> GetByIdAsync(int id);
        Task<Filiais?> GetByCnpjAsync(string cnpj);
        Task<IEnumerable<Registers>> GetAllAsync();
        Task AddAsync(Registers register);
        Task UpdateAsync(Registers register);
        Task RemoveAsync(Registers registers);
    }
}