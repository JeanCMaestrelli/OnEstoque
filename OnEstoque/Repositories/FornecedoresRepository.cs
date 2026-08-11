using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnEstoque.Repositories
{
    public class FornecedoresRepository : IFornecedoresRepository
    {
        private readonly AppDbContext _ctx;
        public FornecedoresRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Fornecedores fornecedor)
        {
            fornecedor.CreatedAt = DateTime.Now;
            fornecedor.UpdatedAt = DateTime.Now;
            await _ctx.Fornecedores.AddAsync(fornecedor);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Fornecedores>> GetByTenantAsync(int tenantId)
        {
            return await _ctx.Fornecedores
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && !p.Deleted)
                .ToListAsync();
        }

        public async Task<Fornecedores?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.Fornecedores.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && !p.Deleted);
        }

        public async Task RemoveAsync(Fornecedores fornecedor)
        {
            _ctx.Fornecedores.Update(fornecedor);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Fornecedores fornecedor)
        {
            _ctx.Fornecedores.Update(fornecedor);
            await _ctx.SaveChangesAsync();
        }
    }

}
