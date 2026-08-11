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
    public class EstoquesFiliaisRepository : IEstoquesFiliaisRepository
    {
        private readonly AppDbContext _ctx;
        public EstoquesFiliaisRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(EstoquesFiliais estoquesFiliais)
        {
            estoquesFiliais.CreatedAt = DateTime.Now;
            estoquesFiliais.UpdatedAt = DateTime.Now;
            await _ctx.EstoquesFiliais.AddAsync(estoquesFiliais);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<EstoquesFiliais>> GetByTenantAsync(int tenantId, int filialId)
        {
            return await _ctx.EstoquesFiliais
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && p.FilialId == filialId && !p.Deleted)
                .ToListAsync();
        }

        public async Task<EstoquesFiliais?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.EstoquesFiliais.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && !p.Deleted);
        }

        public async Task RemoveAsync(EstoquesFiliais estoquesFiliais)
        {
            _ctx.EstoquesFiliais.Update(estoquesFiliais);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(EstoquesFiliais estoquesFiliais)
        {
            _ctx.EstoquesFiliais.Update(estoquesFiliais);
            await _ctx.SaveChangesAsync();
        }
    }

}
