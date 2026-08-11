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
    public class PerfisRepository : IPerfisRepository
    {
        private readonly AppDbContext _ctx;
        public PerfisRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Perfis perfil)
        {
            perfil.CreatedAt = DateTime.Now;
            perfil.UpdatedAt = DateTime.Now;
            await _ctx.Perfis.AddAsync(perfil);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Perfis>> GetByTenantAsync(int tenantId)
        {
            return await _ctx.Perfis
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && !p.Deleted)
                .ToListAsync();
        }

        public async Task<Perfis?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.Perfis.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && !p.Deleted);
        }

        public async Task RemoveAsync(Perfis perfil)
        {
            _ctx.Perfis.Update(perfil);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Perfis perfil)
        {
            await using var transaction = await _ctx.Database.BeginTransactionAsync();

            if (!perfil.IsActive)
            {
                await _ctx.Usuarios
                    .Where(x => x.PerfilId == perfil.Id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(v => v.IsActive, v => false)
                        .SetProperty(v => v.UpdatedAt, v => DateTime.Now)
                        .SetProperty(v => v.UpdatedBy, v => perfil.UpdatedBy)
                    );
            }
            //else
            //{
            //    await _ctx.Usuarios
            //        .Where(x => x.PerfilId == perfil.Id)
            //        .ExecuteUpdateAsync(s => s
            //            .SetProperty(v => v.IsActive, v => true)
            //            .SetProperty(v => v.UpdatedAt, v => DateTime.Now)
            //            .SetProperty(v => v.UpdatedBy, v => perfil.UpdatedBy)
            //        );
            //}

            _ctx.Perfis.Update(perfil);
            await _ctx.SaveChangesAsync();

            await transaction.CommitAsync();
        }
    }

}
