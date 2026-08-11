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
    public class UnidadesMedidasRepository : IUnidadesMedidasRepository
    {
        private readonly AppDbContext _ctx;
        public UnidadesMedidasRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(UnidadesMedidas medidas)
        {
            medidas.CreatedAt = DateTime.Now;
            medidas.UpdatedAt = DateTime.Now;
            await _ctx.UnidadesMedidas.AddAsync(medidas);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<UnidadesMedidas>> GetByTenantAsync(int tenantId)
        {
            return await _ctx.UnidadesMedidas
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && !p.Deleted)
                .ToListAsync();
        }

        public async Task<UnidadesMedidas?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.UnidadesMedidas.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && !p.Deleted);
        }

        public async Task RemoveAsync(UnidadesMedidas unidadeMedida)
        {
            _ctx.UnidadesMedidas.Update(unidadeMedida);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(UnidadesMedidas unidadeMedida)
        {
            _ctx.UnidadesMedidas.Update(unidadeMedida);
            await _ctx.SaveChangesAsync();
        }
    }

}
