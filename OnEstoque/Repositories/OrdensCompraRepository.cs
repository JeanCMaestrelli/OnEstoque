using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

namespace OnEstoque.Repositories;

public sealed class OrdensCompraRepository : IOrdensCompraRepository
{
    private readonly AppDbContext _db;
    private readonly IMovimentosEstoqueRepository _movimentos;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public OrdensCompraRepository(AppDbContext db, IMovimentosEstoqueRepository movimentos)
    { _db = db; _movimentos = movimentos; }

    private IQueryable<OrdensCompra> Scope(OrdemCompraAcesso a) => _db.OrdensCompra
        .Where(x => x.TenantId == a.TenantId && (a.VerFiliais || x.FilialId == a.FilialId));

    private async Task ValidarFilial(OrdemCompraAcesso a, int filialId)
    {
        if (!a.PermiteFilial(filialId) || !await _db.Filiais.AnyAsync(x => x.TenantId == a.TenantId && x.Id == filialId && x.IsActive))
            throw new OrdemCompraException("Filial não disponível para este usuário.", 403);
    }

    // O bloqueio da ordem serializa sessões, aprovação e fechamento concorrentes.
    private async Task<OrdensCompra> Bloquear(OrdemCompraAcesso a, int id)
    {
        await _db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM ordenscompra WHERE tenantid = {a.TenantId} AND id = {id} AND deleted = false AND ({a.VerFiliais} OR filialid = {a.FilialId}) FOR UPDATE");
        return await Scope(a).Include(x => x.Itens).SingleOrDefaultAsync(x => x.Id == id)
            ?? throw new OrdemCompraException("Ordem de compra não encontrada.", 404);
    }

    private static void ValidarAberta(OrdensCompra ordem, int versao)
    {
        if (ordem.FechadoAt != null || ordem.OrdemCompraStatusId is 3 or 4 or 5)
            throw new OrdemCompraException("Esta ordem já foi encerrada e está disponível apenas para consulta.", 409);
        if (ordem.Versao != versao)
            throw new OrdemCompraException("A ordem foi alterada por outro usuário. Atualize os dados antes de continuar.", 409);
    }

    private static void Atualizar(OrdensCompra ordem, OrdemCompraAcesso a)
    { ordem.Versao++; ordem.UpdatedAt = DateTime.Now; ordem.UpdatedBy = a.UsuarioId; }

    private void Historico(OrdensCompra ordem, OrdemCompraAcesso a, string acao, Guid? sessaoId = null,
        int? movimentoId = null, string? hash = null, string? motivo = null, IEnumerable<int>? itensSessao = null)
    {
        var snapshot = JsonSerializer.Serialize(new
        {
            ordem.Id, ordem.Codigo, ordem.TenantId, ordem.FilialId, ordem.FornecedorId, ordem.OrdemCompraStatusId,
            ordem.Versao, ordem.Observacao, ordem.CreatedAt, ordem.CreatedBy, ordem.AprovadoAt, ordem.AprovadoBy,
            ordem.FechadoAt, ordem.FechadoBy, ordem.Deleted, motivo, itensSessao,
            itens = ordem.Itens.OrderBy(x => x.Id).Select(x => new
            {
                x.Id, x.Codigo, x.InsumoId, x.QuantidadeSolicitada, x.QuantidadeRecebida, x.PrecoUnitario,
                x.Conferido, x.Cancelado, x.ConferidoAt, x.ConferidoBy, x.Observacao, x.Deleted
            })
        }, JsonOptions);
        _db.OrdensCompraHistorico.Add(new OrdensCompraHistorico
        {
            Id = sessaoId ?? Guid.NewGuid(), TenantId = a.TenantId, OrdemCompraId = ordem.Id,
            Acao = acao, Snapshot = snapshot, RequestHash = hash, MovimentosEstoqueId = movimentoId,
            CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId
        });
    }

    public async Task<object> GetOpcoesAsync(OrdemCompraAcesso a) => new
    {
        filiais = await _db.Filiais.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.IsActive && (a.VerFiliais || x.Id == a.FilialId))
            .OrderBy(x => x.NomeFantasia).Select(x => new { x.Id, Nome = x.NomeFantasia }).ToListAsync(),
        fornecedores = await _db.Fornecedores.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.IsActive)
            .OrderBy(x => x.NomeFantasia).Select(x => new { x.Id, Nome = x.NomeFantasia, x.Codigo }).ToListAsync(),
        status = await _db.OrdensCompraStatus.AsNoTracking().Where(x => x.Id <= 5).OrderBy(x => x.Id).ToListAsync()
    };

    public async Task<object> GetInsumosAsync(OrdemCompraAcesso a, int filialId, int fornecedorId)
    {
        await ValidarFilial(a, filialId);
        if (!await _db.Fornecedores.AnyAsync(x => x.TenantId == a.TenantId && x.Id == fornecedorId && x.IsActive))
            throw new OrdemCompraException("Fornecedor não encontrado.");
        var dados = await (from vinculo in _db.InsumosFornecedores.AsNoTracking()
                           join ins in _db.Insumos on new { vinculo.TenantId, Id = vinculo.InsumoId } equals new { ins.TenantId, ins.Id }
                           join un in _db.UnidadesMedidas on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
                           join stock in _db.EstoquesFiliais.Where(x => x.FilialId == filialId && x.IsActive)
                               on new { ins.TenantId, InsumoId = ins.Id } equals new { stock.TenantId, stock.InsumoId } into stocks
                           from stock in stocks.DefaultIfEmpty()
                           where vinculo.TenantId == a.TenantId && vinculo.FornecedorId == fornecedorId && vinculo.IsActive && ins.IsActive && un.IsActive
                           orderby ins.Nome
                           select new { ins.Id, ins.Codigo, ins.Nome, UnidadeId = un.Id, Unidade = un.UnMedida,
                               vinculo.Custo, QuantidadeAtual = stock == null ? 0 : stock.QuantidadeAtual, ins.EstoqueMinimo, ins.EstoqueIdeal }).ToListAsync();
        return dados.Select(x => new { x.Id, x.Codigo, x.Nome, x.UnidadeId, x.Unidade, x.Custo, x.QuantidadeAtual,
            x.EstoqueMinimo, x.EstoqueIdeal, EstoqueStatusId = EstoqueIndicador.Calcular(x.QuantidadeAtual, x.EstoqueMinimo, x.EstoqueIdeal) }).ToList();
    }

    public async Task<object> GetListaAsync(OrdemCompraAcesso a, int filialId, int page, int pageSize, int? statusId, bool incluirExcluidas = false)
    {
        await ValidarFilial(a, filialId);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        // IgnoreQueryFilters nos joins afeta a consulta inteira; a exclusão deve ser explícita.
        var query = Scope(a).IgnoreQueryFilters().AsNoTracking().Where(x => (incluirExcluidas || !x.Deleted)
            && x.FilialId == filialId && (!statusId.HasValue || x.OrdemCompraStatusId == statusId));
        var totalItems = await query.CountAsync();
        var items = await (from ordem in query
                           join forn in _db.Fornecedores.IgnoreQueryFilters() on new { ordem.TenantId, Id = ordem.FornecedorId } equals new { forn.TenantId, forn.Id }
                           join status in _db.OrdensCompraStatus on ordem.OrdemCompraStatusId equals status.Id
                           orderby ordem.Id descending
                           select new { ordem.Id, ordem.Codigo, ordem.FilialId, ordem.FornecedorId, Fornecedor = forn.NomeFantasia,
                               ordem.OrdemCompraStatusId, status.Status, ordem.CreatedAt, ordem.AprovadoAt, ordem.FechadoAt, ordem.Versao, ordem.Deleted, ordem.DeletedAt,
                               TemRecebimento = ordem.Itens.Any(x => (!x.Deleted || ordem.Deleted && x.DeletedAt >= ordem.DeletedAt) && x.QuantidadeRecebida > 0),
                               Total = ordem.Itens.Where(x => !x.Deleted || ordem.Deleted && x.DeletedAt >= ordem.DeletedAt).Sum(x => x.QuantidadeSolicitada * x.PrecoUnitario) })
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new { items, totalItems, page, pageSize, totalPages = (int)Math.Ceiling(totalItems / (double)pageSize) };
    }

    public async Task<object> GetAsync(OrdemCompraAcesso a, int id, bool incluirExcluidas = false)
    {
        var ordem = await Scope(a).IgnoreQueryFilters().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && (incluirExcluidas || !x.Deleted))
            ?? throw new OrdemCompraException("Ordem de compra não encontrada.", 404);
        var itens = await (from item in _db.OrdensCompraItem.IgnoreQueryFilters().AsNoTracking()
                           join ins in _db.Insumos.IgnoreQueryFilters() on new { item.TenantId, Id = item.InsumoId } equals new { ins.TenantId, ins.Id }
                           join un in _db.UnidadesMedidas.IgnoreQueryFilters() on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
                           where item.TenantId == a.TenantId && item.OrdemCompraId == id && (!item.Deleted || ordem.Deleted && item.DeletedAt >= ordem.DeletedAt)
                           orderby item.Id
                           select new { item.Id, item.InsumoId, Insumo = ins.Nome, Unidade = un.UnMedida,
                               item.QuantidadeSolicitada, item.QuantidadeRecebida, item.PrecoUnitario, item.Conferido, item.Cancelado,
                               item.ConferidoAt, item.ConferidoBy, item.Observacao }).ToListAsync();
        var historico = await (from h in _db.OrdensCompraHistorico.AsNoTracking()
                               join u in _db.Usuarios.IgnoreQueryFilters() on new { h.TenantId, Id = h.CreatedBy } equals new { u.TenantId, u.Id } into usuarios
                               from usuario in usuarios.DefaultIfEmpty()
                               join m in _db.MovimentosEstoque.IgnoreQueryFilters() on new { h.TenantId, Id = h.MovimentosEstoqueId } equals new { m.TenantId, Id = (int?)m.Id } into movimentos
                               from movimento in movimentos.DefaultIfEmpty()
                               where h.TenantId == a.TenantId && h.OrdemCompraId == id
                               orderby h.CreatedAt descending, h.Id
                               select new { h.Id, h.Acao, h.Snapshot, h.CreatedAt, h.CreatedBy, Usuario = usuario == null ? "-" : usuario.Nome, h.MovimentosEstoqueId,
                                   MovimentoCodigo = movimento == null ? (int?)null : movimento.Codigo }).ToListAsync();
        var filial = await _db.Filiais.IgnoreQueryFilters().Where(x => x.TenantId == a.TenantId && x.Id == ordem.FilialId).Select(x => x.NomeFantasia).FirstAsync();
        var fornecedor = await _db.Fornecedores.IgnoreQueryFilters().Where(x => x.TenantId == a.TenantId && x.Id == ordem.FornecedorId).Select(x => x.NomeFantasia).FirstAsync();
        var status = await _db.OrdensCompraStatus.Where(x => x.Id == ordem.OrdemCompraStatusId).Select(x => x.Status).FirstAsync();
        return new { ordem, filial, fornecedor, status, itens, historico };
    }

    public async Task<int> SalvarAsync(OrdemCompraAcesso a, int? id, OrdemCompraSalvarRequest request)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        await ValidarFilial(a, request.FilialId);
        if (!await _db.Fornecedores.AnyAsync(x => x.TenantId == a.TenantId && x.Id == request.FornecedorId && x.IsActive))
            throw new OrdemCompraException("Fornecedor não disponível.");
        if (request.Itens.Count == 0 || request.Itens.Count > 300 || request.Itens.Select(x => x.InsumoId).Distinct().Count() != request.Itens.Count)
            throw new OrdemCompraException("Inclua itens sem repetir o insumo na ordem.");
        foreach (var item in request.Itens)
            if (!ValorValido(item.QuantidadeSolicitada, false) || !ValorValido(item.PrecoUnitario, true))
                throw new OrdemCompraException("Informe quantidades positivas e preços não negativos, com até duas casas decimais.");
        var ids = request.Itens.Select(x => x.InsumoId).ToList();
        var validos = await (from vinculo in _db.InsumosFornecedores
                             join ins in _db.Insumos on new { vinculo.TenantId, Id = vinculo.InsumoId } equals new { ins.TenantId, ins.Id }
                             where vinculo.TenantId == a.TenantId && vinculo.FornecedorId == request.FornecedorId && vinculo.IsActive && ins.IsActive && ids.Contains(ins.Id)
                             select ins.Id).Distinct().CountAsync();
        if (validos != ids.Count) throw new OrdemCompraException("Todos os insumos devem estar ativos e vinculados ao fornecedor escolhido.");
        var ordem = id.HasValue ? await Bloquear(a, id.Value) : new OrdensCompra { TenantId = a.TenantId, CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId, OrdemCompraStatusId = 1 };
        if (id.HasValue)
        {
            ValidarAberta(ordem, request.Versao);
            if (ordem.OrdemCompraStatusId != 1) throw new OrdemCompraException("Somente ordens pendentes podem ser editadas.", 409);
            Atualizar(ordem, a);
        }
        else _db.OrdensCompra.Add(ordem);
        // Mesma sequência por tenant adotada nos demais cadastros, protegida contra inserções concorrentes.
        await _db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(821002, {a.TenantId})");
        ordem.FilialId = request.FilialId; ordem.FornecedorId = request.FornecedorId; ordem.Observacao = request.Observacao?.Trim();
        foreach (var antigo in ordem.Itens.Where(x => !ids.Contains(x.InsumoId)))
        { antigo.Deleted = true; antigo.DeletedAt = DateTime.Now; antigo.DeletedBy = a.UsuarioId; }
        foreach (var dto in request.Itens)
        {
            var item = ordem.Itens.SingleOrDefault(x => x.InsumoId == dto.InsumoId && !x.Deleted);
            if (item == null)
            {
                item = new OrdensCompraItem { TenantId = a.TenantId, InsumoId = dto.InsumoId, CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId };
                ordem.Itens.Add(item);
            }
            item.QuantidadeSolicitada = dto.QuantidadeSolicitada; item.PrecoUnitario = dto.PrecoUnitario;
            item.UpdatedAt = DateTime.Now; item.UpdatedBy = a.UsuarioId;
        }
        await _db.SaveChangesAsync();
        Historico(ordem, a, id.HasValue ? "Edicao" : "Criacao");
        await _db.SaveChangesAsync(); await tx.CommitAsync();
        return ordem.Id;
    }

    private static bool ValorValido(decimal valor, bool zero) => valor >= (zero ? 0 : 0.01m) && valor <= 1_000_000_000m && decimal.Round(valor, 2) == valor;

    public async Task AprovarAsync(OrdemCompraAcesso a, int id, OrdemCompraAcaoRequest request)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        var ordem = await Bloquear(a, id); ValidarAberta(ordem, request.Versao);
        if (ordem.OrdemCompraStatusId != 1) throw new OrdemCompraException("Somente ordens pendentes podem ser aprovadas.", 409);
        ordem.OrdemCompraStatusId = 2; ordem.AprovadoAt = DateTime.Now; ordem.AprovadoBy = a.UsuarioId;
        Atualizar(ordem, a); Historico(ordem, a, "Aprovacao");
        await _db.SaveChangesAsync(); await tx.CommitAsync();
    }

    public async Task ReceberAsync(OrdemCompraAcesso a, int id, OrdemCompraReceberRequest request)
    {
        if (request.SessaoId == Guid.Empty || request.Itens.Count == 0 || request.Itens.Count > 300 || request.Itens.Select(x => x.Id).Distinct().Count() != request.Itens.Count)
            throw new OrdemCompraException("Informe a sessão e os itens que serão conferidos, sem repetições.");
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
        { request.Versao, itens = request.Itens.OrderBy(x => x.Id) }, JsonOptions))));
        await using var tx = await _db.Database.BeginTransactionAsync();
        var ordem = await Bloquear(a, id);
        var anterior = await _db.OrdensCompraHistorico.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.OrdemCompraId == id && x.Id == request.SessaoId);
        if (anterior != null)
        {
            if (anterior.Acao != "Recebimento" || anterior.RequestHash != hash) throw new OrdemCompraException("Esta sessão já foi usada com outros dados.", 409);
            await tx.CommitAsync(); return;
        }
        ValidarAberta(ordem, request.Versao);
        if (ordem.OrdemCompraStatusId != 2) throw new OrdemCompraException("A ordem precisa estar aprovada e a receber.", 409);
        var recebidos = new List<OrdensCompraItem>();
        foreach (var dto in request.Itens)
        {
            var item = ordem.Itens.SingleOrDefault(x => x.Id == dto.Id && !x.Deleted)
                ?? throw new OrdemCompraException("Item não encontrado nesta ordem.");
            if (item.Conferido) throw new OrdemCompraException("Um dos itens já foi conferido. Atualize a ordem.", 409);
            if (dto.Cancelado && dto.QuantidadeRecebida is not (null or 0)) throw new OrdemCompraException("O cancelamento do item é integral e não recebe quantidade.");
            if (!dto.Cancelado && (!dto.QuantidadeRecebida.HasValue || !ValorValido(dto.QuantidadeRecebida.Value, true)))
                throw new OrdemCompraException("Informe a quantidade efetivamente recebida de cada item, com até duas casas decimais.");
            item.Conferido = true; item.Cancelado = dto.Cancelado; item.QuantidadeRecebida = dto.Cancelado ? 0 : dto.QuantidadeRecebida!.Value;
            item.ConferidoAt = DateTime.Now; item.ConferidoBy = a.UsuarioId; item.UpdatedAt = DateTime.Now; item.UpdatedBy = a.UsuarioId;
            item.Observacao = dto.Observacao?.Trim();
            if (item.QuantidadeRecebida > 0) recebidos.Add(item);
        }
        Atualizar(ordem, a);
        int? movimentoId = null;
        if (recebidos.Count > 0)
        {
            await _db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({a.TenantId}, {ordem.FilialId})");
            var movimento = new MovimentosEstoque { TenantId = a.TenantId, FilialId = ordem.FilialId, IdOC = ordem.Id,
                MovimentoTipoId = 6, AprovStatusId = 2, UsuarioAprovadorId = a.UsuarioId, CreatedAt = DateTime.Now,
                CreatedBy = a.UsuarioId, UpdatedAt = DateTime.Now, UpdatedBy = a.UsuarioId, Motivo = $"Recebimento da OC {ordem.Codigo}; sessão {request.SessaoId}" };
            _db.MovimentosEstoque.Add(movimento); await _db.SaveChangesAsync(); movimentoId = movimento.Id;
            foreach (var item in recebidos.OrderBy(x => x.InsumoId))
            {
                var insumo = await _db.Insumos.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.Id == item.InsumoId)
                    ?? throw new OrdemCompraException("Um insumo da ordem não está mais disponível para recebimento.");
                var atual = await _db.EstoquesFiliais.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.FilialId == ordem.FilialId && x.InsumoId == item.InsumoId && x.IsActive)
                    .Select(x => x.QuantidadeAtual).FirstOrDefaultAsync();
                _db.MovimentosEstoqueItens.Add(new MovimentosEstoqueItens { MovimentosEstoqueId = movimento.Id, OrdemCompraItemId = item.Id,
                    InsumoId = item.InsumoId, FornecedorId = ordem.FornecedorId, UnidadeMedidaId = insumo.UnidadeMedidaId,
                    Quantidade = item.QuantidadeRecebida, QuantidadeAtual = atual, ValorUnitario = item.PrecoUnitario,
                    CustoTotal = item.QuantidadeRecebida * item.PrecoUnitario, CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId });
            }
            await _db.SaveChangesAsync();
            var entrada = await _movimentos.Entrada(movimento);
            if (!entrada.IsOk) throw new OrdemCompraException(entrada.Error ?? "Não foi possível registrar a entrada de estoque.");
        }
        Historico(ordem, a, "Recebimento", request.SessaoId, movimentoId, hash, itensSessao: request.Itens.Select(x => x.Id));
        await _db.SaveChangesAsync(); await tx.CommitAsync();
    }

    public async Task EncerrarAsync(OrdemCompraAcesso a, int id, OrdemCompraAcaoRequest request, bool cancelar)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        var ordem = await Bloquear(a, id); ValidarAberta(ordem, request.Versao);
        if (cancelar)
        {
            if (ordem.Itens.Any(x => x.QuantidadeRecebida > 0)) throw new OrdemCompraException("A ordem possui recebimentos e não pode ser cancelada totalmente. Utilize o fechamento.", 409);
            foreach (var item in ordem.Itens.Where(x => !x.Conferido))
            { item.Cancelado = true; item.Conferido = true; item.ConferidoAt = DateTime.Now; item.ConferidoBy = a.UsuarioId; item.UpdatedAt = DateTime.Now; item.UpdatedBy = a.UsuarioId; }
            ordem.OrdemCompraStatusId = 5;
        }
        else
        {
            if (ordem.OrdemCompraStatusId != 2) throw new OrdemCompraException("Apenas ordens aprovadas podem ser fechadas.", 409);
            ordem.OrdemCompraStatusId = OrdensCompraFluxo.StatusFinal(ordem.Itens);
        }
        ordem.FechadoAt = DateTime.Now; ordem.FechadoBy = a.UsuarioId; Atualizar(ordem, a);
        Historico(ordem, a, cancelar ? "Cancelamento" : "Fechamento", motivo: request.Motivo?.Trim());
        await _db.SaveChangesAsync(); await tx.CommitAsync();
    }

    public async Task ExcluirAsync(OrdemCompraAcesso a, int id, OrdemCompraAcaoRequest request)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        var ordem = await Bloquear(a, id); ValidarAberta(ordem, request.Versao);
        if (ordem.OrdemCompraStatusId != 1) throw new OrdemCompraException("Somente ordens pendentes podem ser excluídas.", 409);
        ordem.Deleted = true; ordem.DeletedAt = DateTime.Now; ordem.DeletedBy = a.UsuarioId; Atualizar(ordem, a);
        foreach (var item in ordem.Itens) { item.Deleted = true; item.DeletedAt = DateTime.Now; item.DeletedBy = a.UsuarioId; }
        Historico(ordem, a, "Exclusao", motivo: request.Motivo?.Trim());
        await _db.SaveChangesAsync(); await tx.CommitAsync();
    }
}
