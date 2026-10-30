using Dapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnEstoque.Repositories
{
    public class MovimentosEstoqueRepository : IMovimentosEstoqueRepository
    {
        private readonly AppDbContext _ctx;
        private readonly DapperContext _context;
        private readonly IEstoquesFiliaisRepository _estoquesFiliais;

        public MovimentosEstoqueRepository(AppDbContext ctx, DapperContext context, IEstoquesFiliaisRepository estoquesFiliais)
        {
            _ctx = ctx;
            _context = context;
            _estoquesFiliais = estoquesFiliais;
        }

        public async Task<ResponseDto<int>> AddAsync(MovimentosEstoqueDTO dto)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            // Inserir movimento
            var movimentoId = await connection.ExecuteScalarAsync<int>(
                @"INSERT INTO MovimentosEstoque
                  (TenantId, FilialId, FilialTransfId, MovimentoTipoId, Motivo, AprovStatusId, CreatedAt, CreatedBy,IdOC,IdOE)
                  VALUES (@TenantId, @FilialId, @FilialTransfId, @MovimentoTipoId, @Motivo, @AprovStatusId, @CreatedAt, @CreatedBy, @IdOC,@IdOE)
                  RETURNING Id;",
                new
                {
                    TenantId = dto.TenantId,
                    FilialId = dto.FilialId,
                    FilialTransfId = dto.FilialTransferenciaId,
                    MovimentoTipoId = dto.MovimentoTipoId,
                    Motivo = dto.Motivo ?? null,
                    AprovStatusId = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = dto.CreatedBy,
                    IdOC = dto.IdOC,
                    IdOE = dto.IdOE
                },
                transaction
            );

            // Inserir itens
            foreach (var i in dto.Itens)
            {
                await connection.ExecuteAsync(
                    @"INSERT INTO MovimentosEstoqueItens
                (MovimentosEstoqueId, InsumoId, FornecedorId, UnidadeMedidaId, Quantidade, QuantidadeAtual, ValorUnitario, CustoTotal, CreatedAt, CreatedBy)
                VALUES (@MovimentosEstoqueId, @InsumoId, @FornecedorId, @UnidadeMedidaId, @Quantidade, @QuantidadeAtual, @ValorUnitario, @CustoTotal, @CreatedAt, @CreatedBy);",
                    new
                    {
                        MovimentosEstoqueId = movimentoId,
                        InsumoId = i.InsumoId,
                        FornecedorId = i.FornecedorId ?? 0,
                        UnidadeMedidaId = i.UnidadeId,
                        Quantidade = i.Quantidade,
                        QuantidadeAtual = i.QuantidadeAtual,
                        ValorUnitario = i.ValorUnitario,
                        CustoTotal = i.ValorUnitario * i.Quantidade,
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.CreatedBy
                    },
                    transaction
                );
            }

            // Confirmar transação
            transaction.Commit();

            connection.Close();

            return new ResponseDto<int> { IsOk = true, data = movimentoId };
        }

        public async Task<PagedResult<MovimentosEstoqueDesc>> GetMovimentosAsync(int tenantId, int filialId, int page, int pageSize, int? statusId = null, int? codigo = null)
        {
            var query = @"SELECT 
                            mov.*,
                            mtp.movimento as movimentotipo,
                            aps.""status"" AS status,
                            usr.nome as usraprov,
                            usrc.nome AS usrcriacao,
                            fil.nomefantasia AS filialorigemdestino
                        FROM movimentosestoque mov
                        INNER JOIN movimentostipos mtp ON
                            mov.movimentotipoid = mtp.id
                        INNER JOIN aprovacaostatus aps ON
                            mov.aprovstatusid = aps.id
                        INNER JOIN usuarios usrc ON
                            mov.tenantid = usrc.tenantid AND
                            mov.createdby = usrc.id
                        LEFT JOIN filiais fil ON
                            mov.tenantid = fil.tenantid AND
                            mov.filialtransfid = fil.id
                        LEFT JOIN usuarios usr ON
                            mov.tenantid = usr.tenantid AND
                            mov.usuarioaprovadorid = usr.id
                        WHERE
                            mov.tenantid = @tenantId AND 
                            mov.filialid = @filialId AND
                            mov.deleted = false AND
                            (CAST(@statusId AS integer) IS NULL OR mov.aprovstatusid = @statusId) AND
                            (CAST(@codigo AS integer) IS NULL OR mov.codigo = @codigo) ORDER BY mov.id DESC
                  LIMIT @pageSize OFFSET @offset";

            var countQuery = @"SELECT COUNT(*) FROM movimentosestoque mov
                            WHERE mov.tenantid = @tenantId AND 
                                  mov.filialid = @filialId AND
                                  mov.deleted = false AND
                                  (CAST(@statusId AS integer) IS NULL OR mov.aprovstatusid = @statusId) AND
                                  (CAST(@codigo AS integer) IS NULL OR mov.codigo = @codigo)";


            var parameters = new 
            { 
                statusId, codigo,
                tenantId, 
                filialId, 
                pageSize, 
                offset = (page - 1) * pageSize 
            };

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<MovimentosEstoqueDesc>(query, parameters);

                // Total de registros
                var totalItems = await connection.ExecuteScalarAsync<long>(countQuery, parameters);

                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                connection.Close();

                return new PagedResult<MovimentosEstoqueDesc>
                {
                    Items = result.ToList(),
                    Page = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = totalPages
                };
            }
        }

        public async Task<IEnumerable<MovimentosTipos>> GetMovimentosTiposAsync()
        {
            var query = @"SELECT * FROM movimentostipos where id not in (3,4,6,7,8,9,10)";

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<MovimentosTipos>(query);
                connection.Close();
                return result.ToList();
            }
        }

        public async Task<IEnumerable<MovimentosEstoqueItensDesc>> GetItensMovimentosAsync(int TenantId, int MovimentosEstoqueId)
        {
            var query = @"SELECT 
                            mei.id,
                            me.tenantid,
                            mei.movimentosestoqueid,
                            mei.insumoid,
                            ins.nome AS insumo,
                            mei.unidademedidaid,
                            unm.unmedida || ' - ' || unm.descricao AS unidademedida,
                            mei.fornecedorid,
                            frn.nomefantasia AS fornecedor,
                            COALESCE(mei.quantidade, 0) AS quantidade,
                            COALESCE(mei.quantidadeatual, 0) AS quantidadeatual,
                            COALESCE(mei.valorunitario, 0) AS valorunitario,
                            COALESCE(mei.custototal, 0) AS custototal,
                            mei.createdat,
                            mei.createdby,
                            mei.updatedat,
                            mei.updatedby
                        FROM movimentosestoqueitens mei
                        INNER JOIN movimentosestoque me 
                            ON mei.movimentosestoqueid = me.id
                        INNER JOIN insumos ins 
                            ON mei.insumoid = ins.id
                        INNER JOIN unidadesmedidas unm 
                            ON mei.unidademedidaid = unm.id
                        LEFT JOIN fornecedores frn 
                            ON mei.fornecedorid = frn.id
                        WHERE me.tenantid = @TenantId
                          AND mei.movimentosestoqueid = @MovimentosEstoqueId
                          AND me.deleted = false;
                        ";

            var parameters = new { TenantId, MovimentosEstoqueId };
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<MovimentosEstoqueItensDesc>(query, parameters);
                connection.Close();
                return result.ToList();
            }
        }

        public async Task<MovimentosEstoque?> GetByIdAsync(int tenantId, int id)
        {
            return await _ctx.MovimentosEstoque.AsNoTracking()
                .Where(p => p.Id == id && p.TenantId == tenantId && !p.Deleted).FirstOrDefaultAsync();
               
        }

        public async Task RemoveAsync(MovimentosEstoque movimento)
        {
            _ctx.MovimentosEstoque.Update(movimento);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(MovimentosEstoqueDTO dto)
        {
            return; // Implementação futura
        }

        public async Task<ResponseDto> AprovarMovimentoAsync(int tenantId, int usuarioId, int id, int aprovado, string? motivo)
        {
            await using var transaction = await _ctx.Database.BeginTransactionAsync();
            await _ctx.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM movimentosestoque WHERE tenantid = {tenantId} AND id = {id} AND deleted = false FOR UPDATE");
            var movimento = await _ctx.MovimentosEstoque
                .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == id);

            if (movimento == null)
            {
                return new ResponseDto { IsOk = false, Error = "Movimento não encontrado.", data = null };
            }

            if (movimento.AprovStatusId != 1)
                return new ResponseDto { IsOk = false, Error = "Somente movimentos pendentes podem ser alterados." };

            if (movimento.MovimentoTipoId == 10 && (aprovado == 3 || aprovado == 5))
                return new ResponseDto { IsOk = false, Error = "Retorno de transferência só pode ser aprovado." };

            if ((aprovado == 3 || aprovado == 5) && string.IsNullOrWhiteSpace(motivo))
                return new ResponseDto { IsOk = false, Error = "Informe o motivo para rejeitar ou cancelar o movimento." };

            if (movimento.AprovStatusId == 2)
                return new ResponseDto { IsOk = false, Error = "Este movimento já foi aprovado." };
            if (movimento.AprovStatusId == 3)
                return new ResponseDto { IsOk = false, Error = "Este movimento já foi reprovado." };
            if (movimento.AprovStatusId == 5)
                return new ResponseDto { IsOk = false, Error = "Este movimento já foi cancelado." };


            movimento.UsuarioAprovadorId = usuarioId;
            movimento.AprovStatusId = aprovado;
            if (aprovado == 3 || aprovado == 5)
                movimento.Motivo = motivo!.Trim();
            movimento.UpdatedAt = DateTime.Now;
            movimento.UpdatedBy = usuarioId;

            var retorno = new ResponseDto();

            switch (aprovado)
            {
                case 2:
                    // Aprovado
                    retorno = await MovimentarEstoque(movimento);
                    break;

                case 3:
                case 5:

                    // 3 = Rejeitado 5 = Cancelado;
                    if(movimento.MovimentoTipoId == 9 || movimento.MovimentoTipoId == 10)
                        retorno = await CancelarRejeitarTransferencia(movimento);
                    else
                        retorno = CancelarRejeitarMovimentoFilial(movimento);
                    break;
                    
                case 4:
                    break;
            }

            if(!retorno.IsOk)
            {
                return retorno;
            }
                
            await _ctx.SaveChangesAsync();
            await transaction.CommitAsync();

            return retorno;

        }

        // 1 = Entrada, 2 = Saída, 3 = Retorno, 4 = Ajuste, 5 = Transferência
        public async Task<ResponseDto> MovimentarEstoque(MovimentosEstoque movimento)
        {
            if (_ctx.Database.CurrentTransaction != null)
                await _ctx.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({movimento.TenantId}, {movimento.FilialId})");
            // 1 = Entrada, 2 = Saída, 3 = Retorno, 4 = Ajuste, 5 = Transferência
            switch (movimento.MovimentoTipoId)
            {
                case 1:
                case 9:// 1 = Entrada
                case 10:
                    return await Entrada(movimento);
                case 2:// 2 = Saída
                    return await Saida(movimento);
                case 3:// 3 = Retorno
                    return await Retorno(movimento);
                case 4://4 = Ajuste
                    return await Ajuste(movimento);
                case 5:// 5 = Transferência
                    return await Transferencia(movimento);
                default:
                    return new ResponseDto { IsOk = false, data = "Tipo de movimento inválido." };
            }
        }

        public async Task<ResponseDto> Entrada(MovimentosEstoque movimento)
        {
            try
            {
                if (_ctx.Database.CurrentTransaction != null)
                    await _ctx.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({movimento.TenantId}, {movimento.FilialId})");
                var itens = _ctx.MovimentosEstoqueItens
                    .AsNoTracking()
                    .Where(x => x.MovimentosEstoqueId == movimento.Id)
                    .ToList();

                var itensEstoqueAdd = new List<EstoquesFiliais>();

                foreach (var item in itens)
                {
                    var itemExiste = _ctx.EstoquesFiliais
                        .FirstOrDefault(x => x.TenantId == movimento.TenantId &&
                                             x.FilialId == movimento.FilialId &&
                                             x.InsumoId == item.InsumoId &&
                                             x.IsActive && !x.Deleted);

                    if (itemExiste != null)
                    {
                        // Atualiza custo médio e quantidade
                        itemExiste.CustoMedio = ((itemExiste.CustoMedio * itemExiste.QuantidadeAtual) +
                                                 (item.ValorUnitario * item.Quantidade)) /
                                                (itemExiste.QuantidadeAtual + item.Quantidade);

                        itemExiste.QuantidadeAtual += item.Quantidade;

                        var statusEstoque = await GetStatusEstoque(itemExiste.TenantId, itemExiste.InsumoId, itemExiste.QuantidadeAtual);
                        if (!statusEstoque.IsOk)
                        {
                            return new ResponseDto
                            {
                                IsOk = false,
                                Error = statusEstoque.Error
                            };
                        }

                        itemExiste.EstoqueStatusId = statusEstoque.data.Codigo;
                        itemExiste.EstoqueMinimo = statusEstoque.data.EstoqueMinimo;
                        itemExiste.EstoqueIdeal = statusEstoque.data.EstoqueIdeal;
                        itemExiste.CustoTotal = itemExiste.CustoMedio * itemExiste.QuantidadeAtual;
                        itemExiste.UpdatedAt = DateTime.Now;
                        itemExiste.UpdatedBy = movimento.CreatedBy;

                        _ctx.EstoquesFiliais.Update(itemExiste);
                    }
                    else
                    {
                        // Novo item de estoque
                        var statusEstoque = await GetStatusEstoque(movimento.TenantId, item.InsumoId, item.Quantidade);
                        if (!statusEstoque.IsOk)
                        {
                            return new ResponseDto
                            {
                                IsOk = false,
                                Error = statusEstoque.Error
                            };
                        }

                        var itemEstoque = new EstoquesFiliais
                        {
                            TenantId = movimento.TenantId,
                            FilialId = movimento.FilialId,
                            InsumoId = item.InsumoId,
                            EstoqueStatusId = statusEstoque.data.Codigo,
                            QuantidadeAtual = item.Quantidade,
                            CustoMedio = item.ValorUnitario,
                            CustoTotal = item.CustoTotal,
                            EstoqueMinimo = statusEstoque.data.EstoqueMinimo,
                            EstoqueIdeal = statusEstoque.data.EstoqueIdeal,
                            CreatedAt = DateTime.Now,
                            CreatedBy = movimento.CreatedBy
                        };

                        itensEstoqueAdd.Add(itemEstoque);
                    }
                }

                if (itensEstoqueAdd.Any())
                    await _ctx.EstoquesFiliais.AddRangeAsync(itensEstoqueAdd);

                return new ResponseDto
                {
                    IsOk = true,
                    data = "Entrada realizada com sucesso."
                };
            }
            catch (Exception ex)
            {
                // Logar o erro aqui (ILogger, Serilog, etc.)
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar entrada de estoque: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> Saida(MovimentosEstoque movimento)
        {
            try
            {
                var itens = await _ctx.MovimentosEstoqueItens
                    .Where(x => x.MovimentosEstoqueId == movimento.Id)
                    .ToListAsync();

                foreach (var item in itens)
                {
                    var estoque = await _ctx.EstoquesFiliais
                        .FirstOrDefaultAsync(x => x.TenantId == movimento.TenantId &&
                                                  x.FilialId == movimento.FilialId &&
                                                  x.InsumoId == item.InsumoId &&
                                                  x.IsActive && !x.Deleted);

                    if (estoque == null)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = $"Insumo {item.InsumoId} não encontrado no estoque da filial {movimento.FilialId}."
                        };
                    }

                    if (estoque.QuantidadeAtual < item.Quantidade)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = $"Estoque insuficiente para o insumo {item.InsumoId}. " +
                                    $"Disponível: {estoque.QuantidadeAtual}, Solicitado: {item.Quantidade}"
                        };
                    }

                    // Atualiza quantidade
                    estoque.QuantidadeAtual -= item.Quantidade;

                    var statusEstoque = await GetStatusEstoque(estoque.TenantId, estoque.InsumoId, estoque.QuantidadeAtual);
                    if (!statusEstoque.IsOk)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = statusEstoque.Error
                        };
                    }

                    estoque.EstoqueMinimo = statusEstoque.data.EstoqueMinimo;
                    estoque.EstoqueIdeal = statusEstoque.data.EstoqueIdeal;

                    estoque.EstoqueStatusId = statusEstoque.data.Codigo;

                    // O custo médio não muda na saída, apenas o custo total
                    estoque.CustoTotal = estoque.CustoMedio * estoque.QuantidadeAtual;

                    estoque.UpdatedAt = DateTime.Now;
                    estoque.UpdatedBy = movimento.CreatedBy;

                    _ctx.EstoquesFiliais.Update(estoque);
                }

                // SaveChangesAsync será chamado no método acima
                return new ResponseDto
                {
                    IsOk = true,
                    data = "Saída realizada com sucesso."
                };
            }
            catch (Exception ex)
            {
                // Aqui você pode logar o erro (ex.Message, ex.StackTrace) para auditoria
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar saída de estoque: {ex.Message}"
                };
            }
        }

        // o retorno precisa ter saido do estoque para retornar, nao tem como retornar insumo que nao existia
        public async Task<ResponseDto> Retorno(MovimentosEstoque movimento)
        {
            try
            {
                var itens = _ctx.MovimentosEstoqueItens
                    .AsNoTracking()
                    .Where(x => x.MovimentosEstoqueId == movimento.Id)
                    .ToList();

                var itensEstoqueAdd = new List<EstoquesFiliais>();

                foreach (var item in itens)
                {
                    var itemExiste = _ctx.EstoquesFiliais
                        .FirstOrDefault(x => x.TenantId == movimento.TenantId &&
                                             x.FilialId == movimento.FilialId &&
                                             x.InsumoId == item.InsumoId &&
                                             x.IsActive && !x.Deleted);

                    if (itemExiste == null)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = $"Não é possível efetuar retorno de insumos, o insumo precisa ter saído do estoque para retornar."
                        };
                    }

                    if (itemExiste != null)
                    {
                        // Atualiza custo médio e quantidade
                        itemExiste.CustoMedio = ((itemExiste.CustoMedio * itemExiste.QuantidadeAtual) +
                                                 (item.ValorUnitario * item.Quantidade)) /
                                                (itemExiste.QuantidadeAtual + item.Quantidade);

                        itemExiste.QuantidadeAtual += item.Quantidade;

                        var statusEstoque = await GetStatusEstoque(itemExiste.TenantId, itemExiste.InsumoId, itemExiste.QuantidadeAtual);
                        if (!statusEstoque.IsOk)
                        {
                            return new ResponseDto
                            {
                                IsOk = false,
                                Error = statusEstoque.Error
                            };
                        }

                        itemExiste.EstoqueMinimo = statusEstoque.data.EstoqueMinimo;
                        itemExiste.EstoqueIdeal = statusEstoque.data.EstoqueIdeal;
                        itemExiste.EstoqueStatusId = statusEstoque.data.Codigo;
                        itemExiste.CustoTotal = itemExiste.CustoMedio * itemExiste.QuantidadeAtual;
                        itemExiste.UpdatedAt = DateTime.Now;
                        itemExiste.UpdatedBy = movimento.CreatedBy;

                        _ctx.EstoquesFiliais.Update(itemExiste);
                    }
                    
                }

                return new ResponseDto
                {
                    IsOk = true,
                    data = "Retorno realizado com sucesso."
                };
            }
            catch (Exception ex)
            {
                // Logar o erro aqui (ILogger, Serilog, etc.)
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar o retorno de estoque: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> Ajuste(MovimentosEstoque movimento)
        {
            try
            {
                var itens = await _ctx.MovimentosEstoqueItens.AsNoTracking()
                    .Where(x => x.MovimentosEstoqueId == movimento.Id)
                    .ToListAsync();

                foreach (var item in itens)
                {
                    var estoque = await _ctx.EstoquesFiliais
                        .FirstOrDefaultAsync(x => x.TenantId == movimento.TenantId &&
                                                  x.FilialId == movimento.FilialId &&
                                                  x.InsumoId == item.InsumoId &&
                                                  x.IsActive && !x.Deleted);

                    if (estoque == null)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = $"Não é possível efetuar ajuste de insumos que não estejam cadastrados no estoque."
                        };
                    }

                    estoque.CustoMedio = item.ValorUnitario;
                    estoque.QuantidadeAtual = item.Quantidade;

                    var statusEstoque = await GetStatusEstoque(estoque.TenantId, estoque.InsumoId, item.Quantidade);
                    if (!statusEstoque.IsOk)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = statusEstoque.Error
                        };
                    }

                    estoque.EstoqueMinimo = statusEstoque.data.EstoqueMinimo;
                    estoque.EstoqueIdeal = statusEstoque.data.EstoqueIdeal;
                    estoque.EstoqueStatusId = statusEstoque.data.Codigo;
                    estoque.CustoTotal = item.ValorUnitario * item.Quantidade;
                    estoque.UpdatedAt = DateTime.Now;
                    estoque.UpdatedBy = movimento.CreatedBy;

                    _ctx.EstoquesFiliais.Update(estoque);

                }

                // SaveChangesAsync será chamado no método acima
                return new ResponseDto
                {
                    IsOk = true,
                    data = "Ajuste realizado com sucesso."
                };
            }
            catch (Exception ex)
            {
                // Aqui você pode logar o erro (ex.Message, ex.StackTrace) para auditoria
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar ajuste de estoque: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> Transferencia(MovimentosEstoque movimento)
        {
            try
            {
                //saída na filial de origem
                var itemOrigem = await Saida(movimento);
                if (!itemOrigem.IsOk)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = itemOrigem.Error
                    };
                }


                //entrada na filial de destino
                var MovimentoDTO = new MovimentosEstoqueDTO();

                MovimentoDTO.TenantId = movimento.TenantId;
                MovimentoDTO.FilialId = movimento.FilialTransfId ?? 0;
                MovimentoDTO.MovimentoTipoId = 9;//Entrada Transf.
                MovimentoDTO.FilialTransferenciaId = movimento.FilialId;
                MovimentoDTO.AprovStatusId = 1;
                MovimentoDTO.Motivo = movimento.Motivo;
                MovimentoDTO.CreatedAt = movimento.CreatedAt;
                MovimentoDTO.CreatedBy = movimento.CreatedBy;

                
                var itens = _ctx.MovimentosEstoqueItens
                   .AsNoTracking()
                   .Where(x => x.MovimentosEstoqueId == movimento.Id)
                   .ToList();

                foreach (var item in itens)
                {
                    MovimentoDTO.Itens.Add(new MovimentoEstoqueItemDto
                    {
                        InsumoId = item.InsumoId,
                        FornecedorId = item.FornecedorId,
                        UnidadeId = item.UnidadeMedidaId,
                        Quantidade = item.Quantidade,
                        QuantidadeAtual = item.QuantidadeAtual,
                        ValorUnitario = item.ValorUnitario
                    });

                }

                var entradaDestino = await AddAsync(MovimentoDTO);
                if(!entradaDestino.IsOk)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = entradaDestino.Error
                    };
                }

                //await AprovarMovimentoAsync(movimento.TenantId, movimento.CreatedBy??0, entradaDestino.data,1);
                //await _ctx.SaveChangesAsync();

                return new ResponseDto
                {
                    IsOk = true,
                    data = "Transferência realizada com sucesso."
                };
            }
            catch (Exception ex)
            {
                // Logar o erro aqui (ILogger, Serilog, etc.)
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar transferência de estoque: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> CancelarRejeitarTransferencia(MovimentosEstoque movimento)
        {
            try
            {
                //retorno para filial de origem
                var MovimentoDTO = new MovimentosEstoqueDTO();

                MovimentoDTO.TenantId = movimento.TenantId;
                MovimentoDTO.FilialId = movimento.FilialTransfId ?? 0;
                MovimentoDTO.MovimentoTipoId = 10;//Retorno Transf.
                MovimentoDTO.FilialTransferenciaId = movimento.FilialId;
                MovimentoDTO.AprovStatusId = 1;
                MovimentoDTO.Motivo = movimento.Motivo;
                MovimentoDTO.CreatedAt = movimento.CreatedAt;
                MovimentoDTO.CreatedBy = movimento.CreatedBy;


                var itens = _ctx.MovimentosEstoqueItens
                   .AsNoTracking()
                   .Where(x => x.MovimentosEstoqueId == movimento.Id)
                   .ToList();

                foreach (var item in itens)
                {
                    MovimentoDTO.Itens.Add(new MovimentoEstoqueItemDto
                    {
                        InsumoId = item.InsumoId,
                        FornecedorId = item.FornecedorId,
                        UnidadeId = item.UnidadeMedidaId,
                        Quantidade = item.Quantidade,
                        QuantidadeAtual = item.QuantidadeAtual,
                        ValorUnitario = item.ValorUnitario
                    });

                }

                var entradaDestino = await AddAsync(MovimentoDTO);
                if (!entradaDestino.IsOk)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = entradaDestino.Error
                    };
                }

                //await AprovarMovimentoAsync(movimento.TenantId, movimento.CreatedBy??0, entradaDestino.data,1);
                //await _ctx.SaveChangesAsync();

                var msg = "";

                if (movimento.AprovStatusId == 5)
                    msg = "A transferência foi cancelada com sucesso.";
                else
                    msg = "A transferência foi rejeitada com sucesso.";


                return new ResponseDto
                    {
                        IsOk = true,
                        data = msg
                    };
            }
            catch (Exception ex)
            {
                // Logar o erro aqui (ILogger, Serilog, etc.)
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar o retorno de transferência de estoque: {ex.Message}"
                };
            }
        }

        public ResponseDto CancelarRejeitarMovimentoFilial(MovimentosEstoque movimento)
        {
            try
            {

                var msg = "";

                if (movimento.AprovStatusId == 3)
                    msg = "Movimento rejeitado com sucesso.";
                else
                    msg = "Movimento cancelado com sucesso.";


                return new ResponseDto
                {
                    IsOk = true,
                    data = msg
                };
            }
            catch (Exception ex)
            {
                // Logar o erro aqui (ILogger, Serilog, etc.)
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao processar o cancelamento/rejeição de movimento de estoque: {ex.Message}"
                };
            }
        }

        private async Task<ResponseDto<Insumos>> GetStatusEstoque(int TenantId, int InsumoId, decimal Quantidade)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var query = @"SELECT nome,estoqueideal, estoqueminimo 
                      FROM insumos 
                      WHERE tenantid = @TenantId AND id = @InsumoId";

                var parameters = new { TenantId, InsumoId };

                var insumos = (await connection.QueryAsync<Insumos>(query, parameters)).ToList();

                if (insumos.Count != 1)
                {
                    return new ResponseDto<Insumos>
                    {
                        IsOk = false,
                        Error = "Insumo não encontrado ou múltiplos insumos encontrados no cadastro.",
                    };
                }

                var insumo = insumos.Single();

                insumo.Codigo = EstoqueIndicador.Calcular(Quantidade, insumo.EstoqueMinimo, insumo.EstoqueIdeal);

                return new ResponseDto<Insumos>
                {
                    IsOk = true,
                    data = insumo
                };
            }
            catch (Exception ex)
            {
                // Aqui você pode logar o erro (ex.Message, ex.StackTrace) para auditoria
                return new ResponseDto<Insumos>
                {
                    IsOk = false,
                    Error = $"Erro inesperado ao consultar estoque: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<InsumoLookupDTO>> GetInsumosLookupAsync(int tenantId, int filialId)
        {
            var query = @"SELECT 
                        ins.id,
                        ins.tenantid,
                        ins.codigo,
                        ins.nome AS insumo,
                        uni.Id AS unidadeid,
                        uni.unmedida || ' - ' || uni.descricao AS unidade,
                        COALESCE(esf.quantidadeatual, 0) AS quantidadeatual,
                        COALESCE(esf.customedio, 0) AS customedio,
                        COALESCE(esf.custototal, 0) AS custototal
                    FROM insumos ins
                    INNER JOIN unidadesmedidas uni 
                        ON ins.tenantid = uni.tenantid 
                       AND ins.unidademedidaid = uni.id
                    LEFT JOIN estoquesfiliais esf 
                        ON ins.tenantid = esf.tenantid 
                       AND ins.id = esf.insumoid 
                       AND esf.filialid = @filialId
                       AND esf.deleted = false
                    WHERE ins.tenantid = @tenantId 
                      AND ins.deleted = false";


            var parameters = new { tenantId, filialId };
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<InsumoLookupDTO>(query, parameters);
                connection.Close();
                return result.ToList();
            }
        }

    }

}
