using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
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
    public class EstoquesFiliaisRepository : IEstoquesFiliaisRepository
    {
        private readonly AppDbContext _ctx;
        private readonly DapperContext _context;
        public EstoquesFiliaisRepository(AppDbContext ctx,DapperContext context)
        { 
            _ctx = ctx;
            _context = context;
        }

        public async Task AddAsync(EstoquesFiliais estoquesFiliais)
        {
            estoquesFiliais.CreatedAt = DateTime.Now;
            estoquesFiliais.UpdatedAt = DateTime.Now;
            await _ctx.EstoquesFiliais.AddAsync(estoquesFiliais);
            await _ctx.SaveChangesAsync();
        }

        public async Task<PagedResult<EstoqueFiliaisDTO>> GetByTenantAsync(int tenantId, int filialId, int page, int pageSize, int? statusId = null)
        {
            var query = @"SELECT ef.*,
                         fi.nomefantasia AS filial,
                         ins.nome AS insumo,
                         umd.unmedida || ' - ' || umd.descricao AS unidade
                  FROM estoquesfiliais ef
                  INNER JOIN filiais fi 
                      ON ef.tenantid = fi.tenantid AND ef.filialid = fi.id
                  INNER JOIN insumos ins 
                      ON ef.tenantid = ins.tenantid AND ef.insumoid = ins.id
                  INNER JOIN unidadesmedidas umd 
                      ON ins.tenantid = umd.tenantid AND ins.unidademedidaid = umd.id
                  WHERE ef.tenantid = @tenantId 
                    AND ef.filialid = @filialId 
                    AND ef.deleted = false
                    AND (CAST(@statusId AS integer) IS NULL OR ef.estoquestatusid = @statusId)
                  ORDER BY ef.id
                  LIMIT @pageSize OFFSET @offset";

            var countQuery = @"SELECT COUNT(*) 
                       FROM estoquesfiliais ef
                       WHERE ef.tenantid = @tenantId 
                         AND ef.filialid = @filialId 
                         AND ef.deleted = false
                         AND (CAST(@statusId AS integer) IS NULL OR ef.estoquestatusid = @statusId)";

            var parameters = new
            {
                statusId,
                tenantId,
                filialId,
                pageSize,
                offset = (page - 1) * pageSize
            };

            using var connection = _context.CreateConnection();

            // Consulta paginada
            var items = await connection.QueryAsync<EstoqueFiliaisDTO>(query, parameters);

            // Total de registros
            var totalItems = await connection.ExecuteScalarAsync<long>(countQuery, parameters);

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResult<EstoqueFiliaisDTO>
            {
                Items = items.ToList(),
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        /*public async Task<IEnumerable<EstoqueFiliaisDTO>> GetByTenantAsync(int tenantId, int filialId)
        {

            var query = @"SELECT ef.*,
                        fi.nomefantasia AS filial,
                        ins.nome AS insumo,
                        umd.unmedida || ' - ' || umd.descricao AS unidade
                        FROM estoquesfiliais ef
                        INNER JOIN filiais fi ON
                        ef.tenantid = fi.tenantid AND
                        ef.filialid = fi.id
                        INNER JOIN insumos ins ON
                        ef.tenantid = ins.tenantid AND
                        ef.insumoid = ins.id
                        INNER JOIN unidadesmedidas umd ON
                        ins.tenantid = umd.tenantid AND
                        ins.unidademedidaid = umd.id
                        WHERE 
                        ef.tenantid = @tenantId AND 
                        ef.filialid = @filialId AND 
                        ef.deleted = false";

            var parameters = new { tenantId, filialId };
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<EstoqueFiliaisDTO>(query, parameters);
                connection.Close();
                return result.ToList();
            }
            
        }*/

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

        public async Task<IEnumerable<EstoqueStatus>> GetStatusEstoque(int tenantId)
        {
            return await _ctx.EstoqueStatus.AsNoTracking().ToListAsync();
        }
    }

}
