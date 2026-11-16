using Dapper;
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
    public class PermissoesRepository : IPermissoesRepository
    {
        private readonly AppDbContext _ctx;
        private readonly DapperContext _Dapper;
        public PermissoesRepository(AppDbContext ctx, DapperContext dapper)
        {
            _ctx = ctx;
            _Dapper = dapper;
        }

        public async Task<bool> ReferenciasValidasAsync(int tenantId, int perfilId, int telaId, string codTela)
            => await _ctx.Perfis.AnyAsync(x => x.TenantId == tenantId && x.Id == perfilId)
                && await _ctx.Telas.AnyAsync(x => x.Id == telaId && x.CodTela == codTela);

        public async Task AddAsync(Permissoes permissao)
        {
            await _ctx.Permissoes.AddAsync(permissao);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Permissoes>> GetByPerfilAsync(int tenantId, int perfilId)
        {
            string query = "";
            using (var connection = _Dapper.CreateConnection())
            {
                query = @"select * from permissoes 
              where tenantid = @TenantId 
              and idperfil = @PerfilId and deleted = false";


                var result = await connection.QueryAsync<Permissoes>(query, new { TenantId = tenantId, PerfilId = perfilId });

                connection.Close();
                connection.Dispose();

                return result.ToList();
            }

        }

        public async Task<Permissoes?> GetByIdAsync(int tenantId, int id)
            => await _ctx.Permissoes.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId);

        public async Task<Permissoes?> GetByCodTelaAsync(int tenantId, int perfilId, string codTela)
            => await _ctx.Permissoes.AsNoTracking().FirstOrDefaultAsync(p => p.TenantId == tenantId && p.IdPerfil == perfilId && p.CodTela == codTela);

        public async Task RemoveAsync(Permissoes permissoes)
        {
            _ctx.Permissoes.Update(permissoes);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Permissoes permissao)
        {
            _ctx.Permissoes.Update(permissao);
            await _ctx.SaveChangesAsync();
        }
    }

}
