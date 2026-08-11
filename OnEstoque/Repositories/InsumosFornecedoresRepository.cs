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
    public class InsumosFornecedoresRepository : IInsumosFornecedoresRepository
    {
        private readonly AppDbContext _ctx;
        public InsumosFornecedoresRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(InsumosFornecedores insumo)
        {
            insumo.CreatedAt = DateTime.Now;
            insumo.UpdatedAt = DateTime.Now;
            await _ctx.InsumosFornecedores.AddAsync(insumo);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<InsumosFornecedores>> GetByTenantAsync(int tenantId, int fornecedorID)
        {
            return await _ctx.InsumosFornecedores
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && p.FornecedorId == fornecedorID && !p.Deleted)
                .ToListAsync();
        }

        public async Task<InsumosFornecedores?> GetByIdAsync(int tenantId, int id, int fornecedorID)
        {
            return await _ctx.InsumosFornecedores.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && p.FornecedorId == fornecedorID && !p.Deleted);
        }

        public async Task RemoveAsync(InsumosFornecedores insumoFornecedor)
        {
            _ctx.InsumosFornecedores.Update(insumoFornecedor);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(InsumosFornecedores insumoFornecedor)
        {
            _ctx.InsumosFornecedores.Update(insumoFornecedor);
            await _ctx.SaveChangesAsync();
        }
    }

}
