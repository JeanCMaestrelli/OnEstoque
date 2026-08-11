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
    public class InsumosRepository : IInsumosRepository
    {
        private readonly AppDbContext _ctx;
        public InsumosRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Insumos insumo)
        {
            insumo.CreatedAt = DateTime.Now;
            insumo.UpdatedAt = DateTime.Now;
            await _ctx.Insumos.AddAsync(insumo);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Insumos>> GetByTenantAsync(int tenantId)
        {
            return await _ctx.Insumos
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId)
                .ToListAsync();
            
        }

        public async Task<Insumos?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.Insumos.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId);
        }

        public async Task RemoveAsync(Insumos insumo)
        {
            _ctx.Insumos.Update(insumo);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Insumos insumo)
        {
            await using var transaction = await _ctx.Database.BeginTransactionAsync();

            if (!insumo.IsActive)
            {
                await _ctx.InsumosFornecedores
                    .Where(x => x.InsumoId == insumo.Id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(v => v.IsActive, v => false)
                        .SetProperty(v => v.UpdatedAt, v => DateTime.Now)
                    );
            }

            _ctx.Insumos.Update(insumo);
            await _ctx.SaveChangesAsync();

            await transaction.CommitAsync();
        }
    }

}
