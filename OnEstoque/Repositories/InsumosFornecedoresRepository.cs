using Dapper;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Dto;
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
        private readonly DapperContext _context;
        public InsumosFornecedoresRepository(AppDbContext ctx, DapperContext context)
        {
            _ctx = ctx;
            _context = context;
        }

        public async Task AddAsync(InsumosFornecedores insumo)
        {
            insumo.CreatedAt = DateTime.Now;
            insumo.UpdatedAt = DateTime.Now;
            await _ctx.InsumosFornecedores.AddAsync(insumo);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<InsumosFornecedoresDTO>> GetByTenantAsync(int tenantId, int fornecedorID)
        {
            var query = @"SELECT 
                        ifor.*,
                        ins.nome AS insumo,
                        uni.unmedida || ' - ' || uni.descricao AS unidade
                        FROM insumosfornecedores ifor
                        INNER JOIN insumos ins ON
                        ifor.tenantid = ins.tenantid AND
                        ifor.insumoid = ins.id
                        INNER JOIN unidadesmedidas uni ON
                        ins.tenantid = uni.tenantid AND
                        ins.unidademedidaid = uni.id
                        WHERE
                        ifor.tenantid = @tenantId AND 
                        ifor.fornecedorid = @fornecedorID AND 
                        ifor.deleted = false";
                        

            var parameters = new { tenantId, fornecedorID };
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<InsumosFornecedoresDTO>(query, parameters);
                connection.Close();
                return result.ToList();
            }

            //return await _ctx.InsumosFornecedores
            //    .AsNoTracking()
            //    .Where(p => p.TenantId == tenantId && p.FornecedorId == fornecedorID && !p.Deleted)
            //    .ToListAsync();
        }

        public async Task<InsumosFornecedores?> GetByIdAsync(int tenantId, int id, int fornecedorID)
        {
            return await _ctx.InsumosFornecedores.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId && p.FornecedorId == fornecedorID && !p.Deleted);
        }

        public async Task<IEnumerable<InsumosFornecedoresDTO>> GetForncecedoresByInsumoIdAsync(int tenantId, int insumoId)
        {
            var query = @"SELECT 
                        ifor.id,
                        ifor.tenantid,
                        ifor.insumoid,
                        ifor.fornecedorid,
                        ifor.custo,
                        frn.nomefantasia AS fornecedor,
                        ins.nome AS insumo,
                        uni.unmedida || ' - ' || uni.descricao AS unidade
                        FROM insumosfornecedores ifor
                        INNER JOIN insumos ins ON
                        ifor.tenantid = ins.tenantid AND
                        ifor.insumoid = ins.id
                        INNER JOIN unidadesmedidas uni ON
                        ins.tenantid = uni.tenantid AND
                        ins.unidademedidaid = uni.id
                        INNER JOIN fornecedores frn ON
                        ifor.tenantid = frn.tenantid AND
                        ifor.fornecedorid = frn.id
                        WHERE
                        ifor.tenantid = @tenantId AND 
                        ifor.insumoid = @insumoId AND 
                        ifor.deleted = false";


            var parameters = new { tenantId, insumoId };
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<InsumosFornecedoresDTO>(query, parameters);
                connection.Close();
                return result.ToList();
            }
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
