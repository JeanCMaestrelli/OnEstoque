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
    public class FiliaisRepository : IFiliaisRepository
    {
        private readonly AppDbContext _ctx;
        public FiliaisRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Filiais filial)
        {
            filial.CreatedAt = DateTime.Now;
            filial.UpdatedAt = null;
            filial.UpdatedBy = null;
            await _ctx.Filiais.AddAsync(filial);
            await _ctx.SaveChangesAsync();
        }

        public async Task<Filiais?> GetByIdAsync(int tenantId,int id)
        {
            return await _ctx.Filiais.AsNoTracking().FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == id && !f.Deleted);
        }

        public async Task<Filiais?> GetByCnpjAsync(int tenantId, string cnpj)
        {
            return await _ctx.Filiais.AsNoTracking().FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Cnpj == cnpj && !f.Deleted);
        }

        public async Task<Filiais?> GetByMatrizAsync(int tenantId)
        {
            return await _ctx.Filiais.AsNoTracking().FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Matriz == true && !f.Deleted);
        }

        public async Task<IEnumerable<Filiais>> GetAllByTenantAsync(int tenantId)
        {
            return await _ctx.Filiais
                .AsNoTracking()
                .Where(f => f.TenantId == tenantId && !f.Deleted)
                .ToListAsync();
        }

        public async Task RemoveAsync(Filiais filial)
        {
            _ctx.Filiais.Update(filial);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Filiais filial)
        {
            filial.UpdatedAt = DateTime.Now;
            _ctx.Filiais.Update(filial);
            await _ctx.SaveChangesAsync();
        }
    }
}
