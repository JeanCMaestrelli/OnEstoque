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

public sealed class OrdensExpedienteRepository(AppDbContext db, IMovimentosEstoqueRepository movimentos, SecoesRepository secoes) : IOrdensExpedienteRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private sealed record Operacao(string Tipo, int SecaoId, int InsumoId, decimal Quantidade, decimal Custo, int? DestinoSecaoId = null);
    private sealed record DadosEvento(List<Operacao> Operacoes);
    private static string Serialize(object value) => JsonSerializer.Serialize(value, Json);
    private static string Hash(string acao, ExpedienteRequest r) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(acao + Serialize(r))));
    private static void Quantidade(decimal value, bool zero = false, bool signed = false)
    {
        if (decimal.Round(value, 2) != value || Math.Abs(value) > 1_000_000_000m || (!signed && value < (zero ? 0 : .01m)) || (signed && value == 0))
            throw new ExpedienteException("Informe uma quantidade válida, com até duas casas decimais.");
    }
    private static void Gestor(ExpedienteAcesso a) { if (!a.Aprovar) throw new ExpedienteException("A permissão aprovarOE é necessária para esta ação.", 403); }
    private static void Motivo(ExpedienteRequest r) { if (string.IsNullOrWhiteSpace(r.Motivo) || r.Motivo.Length > 1000) throw new ExpedienteException("Informe o motivo, com até 1000 caracteres."); }
    private IQueryable<OrdensExpediente> Scope(ExpedienteAcesso a) => db.OrdensExpediente.Where(x => x.TenantId == a.TenantId && (a.VerFiliais || x.FilialId == a.FilialId));
    private async Task<OrdensExpediente> Bloquear(ExpedienteAcesso a, int id)
    {
        var filial = await Scope(a).AsNoTracking().Where(x => x.Id == id).Select(x => (int?)x.FilialId).SingleOrDefaultAsync()
            ?? throw new ExpedienteException("Ordem de expediente não encontrada.", 404);
        await secoes.ValidarFilial(a, filial);
        // O mesmo lock usado pelas entradas/saídas protege todos os saldos da filial.
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({a.TenantId}, {filial})");
        return await Scope(a).Include(x => x.Itens).SingleAsync(x => x.Id == id);
    }
    public async Task<object> Opcoes(ExpedienteAcesso a) => new {
        Filiais = await db.Filiais.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.IsActive && (a.VerFiliais || x.Id == a.FilialId))
            .OrderBy(x => x.NomeFantasia).Select(x => new { x.Id, Nome = x.NomeFantasia }).ToListAsync(),
        Status = await db.OrdensExpedienteStatus.AsNoTracking().OrderBy(x => x.Id).ToListAsync()
    };
    public async Task<object> Contexto(ExpedienteAcesso a, int filialId)
    {
        await secoes.ValidarFilial(a, filialId);
        var insumos = await (from ins in db.Insumos.AsNoTracking()
            join un in db.UnidadesMedidas on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
            join stock in db.EstoquesFiliais.Where(x => x.FilialId == filialId && x.IsActive) on new { ins.TenantId, InsumoId = ins.Id } equals new { stock.TenantId, stock.InsumoId } into stocks
            from stock in stocks.DefaultIfEmpty()
            where ins.TenantId == a.TenantId && ins.IsActive && un.IsActive
            orderby ins.Nome
            select new { ins.Id, ins.Codigo, ins.Nome, Unidade = un.UnMedida, Quantidade = stock == null ? 0 : stock.QuantidadeAtual }).ToListAsync();
        return new { Secoes = await db.Secoes.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.FilialId == filialId && x.IsActive).OrderBy(x => x.Descricao).Select(x => new { x.Id, x.Codigo, x.Descricao }).ToListAsync(),
            Insumos = insumos, Saldos = await secoes.Saldos(a, filialId),
            Aberta = await Scope(a).AsNoTracking().Where(x => x.FilialId == filialId && (x.OrdemExpedienteStatusId == 1 || x.OrdemExpedienteStatusId == 2)).Select(x => new { x.Id, x.Codigo }).SingleOrDefaultAsync() };
    }
    public async Task<object> Lista(ExpedienteAcesso a, int filialId, int page, int pageSize, int? statusId)
    {
        await secoes.ValidarFilial(a, filialId); page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = Scope(a).AsNoTracking().Where(x => x.FilialId == filialId && (!statusId.HasValue || x.OrdemExpedienteStatusId == statusId));
        var count = await q.CountAsync();
        return new { Items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new { x.Id, x.Codigo, x.FilialId, StatusId = x.OrdemExpedienteStatusId, x.CreatedAt, x.CreatedBy, x.AprovadoAt, x.AprovadoBy, x.FechadoAt, x.FechadoBy, x.Versao }).ToListAsync(),
            TotalItems = count, Page = page, TotalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize)) };
    }
    public async Task<object> Detalhe(ExpedienteAcesso a, int id)
    {
        var ordem = await Scope(a).AsNoTracking().SingleOrDefaultAsync(x => x.Id == id) ?? throw new ExpedienteException("OE não encontrada.", 404);
        var itens = await (from i in db.OrdensExpedienteItem.AsNoTracking()
            join s in db.Secoes.IgnoreQueryFilters() on new { i.TenantId, Id = i.SecaoId } equals new { s.TenantId, s.Id }
            join ins in db.Insumos.IgnoreQueryFilters() on new { i.TenantId, Id = i.InsumoId } equals new { ins.TenantId, ins.Id }
            join un in db.UnidadesMedidas.IgnoreQueryFilters() on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
            where i.TenantId == a.TenantId && i.OrdemExpedienteId == id
            orderby s.Descricao, ins.Nome
            select new { Item = i, Secao = s.Descricao, Insumo = ins.Nome, ins.Codigo, Unidade = un.UnMedida }).ToListAsync();
        var conferencias = await (from c in db.OrdensExpedienteSecao.AsNoTracking()
            join s in db.Secoes.IgnoreQueryFilters() on new { c.TenantId, Id = c.SecaoId } equals new { s.TenantId, s.Id }
            where c.TenantId == a.TenantId && c.OrdemExpedienteId == id
            orderby s.Descricao select new { c.SecaoId, Secao = s.Descricao, c.Conferida, c.ConferidaAt, c.ConferidaBy }).ToListAsync();
        var historico = await (from e in db.OrdensExpedienteEvento.AsNoTracking()
            join u in db.Usuarios.IgnoreQueryFilters() on new { e.TenantId, Id = e.UsuarioId } equals new { u.TenantId, u.Id } into users
            from user in users.DefaultIfEmpty()
            join m in db.MovimentosEstoque.IgnoreQueryFilters() on new { e.TenantId, Id = e.MovimentosEstoqueId } equals new { m.TenantId, Id = (int?)m.Id } into movs
            from mov in movs.DefaultIfEmpty()
            where e.TenantId == a.TenantId && e.OrdemExpedienteId == id
            orderby e.CreatedAt descending, e.Id
            select new { e.Id, e.Tipo, e.Dados, e.Snapshot, e.Motivo, e.EstornoDeId, e.CreatedAt, e.UsuarioId, Usuario = user == null ? "-" : user.Nome, MovimentoCodigo = mov == null ? (int?)null : mov.Codigo,
                Estornado = db.OrdensExpedienteEvento.Any(x => x.TenantId == a.TenantId && x.EstornoDeId == e.Id) }).ToListAsync();
        var responsaveis = conferencias.Select(x => x.ConferidaBy).Concat(new int?[] { ordem.CreatedBy, ordem.AprovadoBy, ordem.FechadoBy }).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var pessoas = await db.Usuarios.IgnoreQueryFilters().Where(x => x.TenantId == a.TenantId && responsaveis.Contains(x.Id)).Select(x => new { x.Id, x.Nome }).ToListAsync();
        return new { Ordem = ordem, Itens = itens.Select(x => new { x.Item, x.Secao, x.Insumo, x.Codigo, x.Unidade, Disponivel = Disponivel(x.Item) }), Conferencias = conferencias, Historico = historico, Pessoas = pessoas };
    }
    private static decimal Disponivel(OrdensExpedienteItem i) => i.SaldoInicial + i.Abastecimentos + i.TransferenciasRecebidas - i.TransferenciasEnviadas - i.Devolucoes - i.Perdas + i.Ajustes;
    private async Task<OrdensExpedienteSecao> SecaoAberta(ExpedienteAcesso a, OrdensExpediente o, int secao)
    {
        if (!await db.Secoes.AnyAsync(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.Id == secao && x.IsActive)) throw new ExpedienteException("Seção inválida para esta filial.");
        var c = db.OrdensExpedienteSecao.Local.SingleOrDefault(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id && x.SecaoId == secao)
            ?? await db.OrdensExpedienteSecao.SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id && x.SecaoId == secao);
        if (c == null) { c = new() { TenantId = a.TenantId, OrdemExpedienteId = o.Id, SecaoId = secao }; db.OrdensExpedienteSecao.Add(c); }
        if (c.Conferida) throw new ExpedienteException("A seção já prestou contas. Um aprovador deve reabrir a conferência antes desta operação.", 409);
        return c;
    }
    private async Task<SecoesSaldos> Saldo(ExpedienteAcesso a, OrdensExpediente o, int secao, int insumo)
    {
        var s = db.SecoesSaldos.Local.SingleOrDefault(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.SecaoId == secao && x.InsumoId == insumo)
            ?? await db.SecoesSaldos.SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.SecaoId == secao && x.InsumoId == insumo);
        if (s == null) { s = new() { TenantId = a.TenantId, FilialId = o.FilialId, SecaoId = secao, InsumoId = insumo }; db.SecoesSaldos.Add(s); }
        return s;
    }
    private async Task<OrdensExpedienteItem> Item(ExpedienteAcesso a, OrdensExpediente o, int secao, int insumo)
    {
        await SecaoAberta(a, o, secao);
        var i = o.Itens.SingleOrDefault(x => x.SecaoId == secao && x.InsumoId == insumo);
        if (i == null) {
            var saldo = await Saldo(a, o, secao, insumo);
            if (!await db.Insumos.IgnoreQueryFilters().AnyAsync(x => x.TenantId == a.TenantId && x.Id == insumo && ((!x.Deleted && x.IsActive) || saldo.Quantidade > 0))) throw new ExpedienteException("Insumo não disponível.");
            i = new() { TenantId = a.TenantId, SecaoId = secao, InsumoId = insumo, SaldoInicial = saldo.Quantidade, CustoMedio = saldo.CustoMedio };
            o.Itens.Add(i);
        }
        return i;
    }
    private async Task<EstoquesFiliais?> Estoque(ExpedienteAcesso a, OrdensExpediente o, int insumo) => await db.EstoquesFiliais
        .SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.InsumoId == insumo && x.IsActive);
    private static void AlterarSaldo(SecoesSaldos s, decimal delta, decimal custo)
    {
        if (s.Quantidade + delta < 0) throw new ExpedienteException("Saldo insuficiente na seção.", 409);
        if (delta > 0) s.CustoMedio = s.Quantidade + delta == 0 ? 0 : decimal.Round((s.Quantidade * s.CustoMedio + delta * custo) / (s.Quantidade + delta), 2);
        s.Quantidade += delta;
    }
    private async Task<int?> Movimento(ExpedienteAcesso a, OrdensExpediente o, IEnumerable<Operacao> operacoes, bool entrada, string motivo, bool aprovacaoInicial = false)
    {
        var itens = operacoes.Where(x => x.Quantidade > 0).GroupBy(x => x.InsumoId).ToList();
        if (itens.Count == 0) return null;
        var mov = new MovimentosEstoque { TenantId = a.TenantId, FilialId = o.FilialId, IdOE = o.Id, MovimentoTipoId = entrada ? 3 : 8, AprovStatusId = 2,
            UsuarioAprovadorId = aprovacaoInicial ? a.UsuarioId : null, CreatedBy = a.UsuarioId, CreatedAt = DateTime.Now, UpdatedBy = a.UsuarioId, UpdatedAt = DateTime.Now, Motivo = motivo };
        db.MovimentosEstoque.Add(mov); await db.SaveChangesAsync();
        foreach (var grupo in itens) {
            var ins = await db.Insumos.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.Id == grupo.Key) ?? throw new ExpedienteException("Insumo não encontrado.");
            var stock = await Estoque(a, o, ins.Id); var qtd = grupo.Sum(x => x.Quantidade);
            if (!entrada && (stock == null || stock.QuantidadeAtual < qtd)) throw new ExpedienteException($"Estoque insuficiente para {ins.Nome}. Atualize a disponibilidade.", 409);
            db.MovimentosEstoqueItens.Add(new() { MovimentosEstoqueId = mov.Id, InsumoId = ins.Id, UnidadeMedidaId = ins.UnidadeMedidaId, FornecedorId = 0,
                Quantidade = qtd, QuantidadeAtual = stock?.QuantidadeAtual ?? 0, ValorUnitario = decimal.Round(grupo.Sum(x => x.Quantidade * x.Custo) / qtd, 2),
                CustoTotal = grupo.Sum(x => x.Quantidade * x.Custo), CreatedBy = a.UsuarioId, CreatedAt = DateTime.Now });
        }
        await db.SaveChangesAsync();
        var result = entrada ? await movimentos.Entrada(mov) : await movimentos.Saida(mov);
        if (!result.IsOk) throw new ExpedienteException(result.Error ?? "Não foi possível movimentar o estoque.", 409);
        await db.SaveChangesAsync(); return mov.Id;
    }
    private async Task Evento(ExpedienteAcesso a, OrdensExpediente o, string tipo, ExpedienteRequest r, string hash, List<Operacao> ops, int? mov = null, Guid? estorno = null)
    {
        await db.SaveChangesAsync();
        var cs = await db.OrdensExpedienteSecao.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id).ToListAsync();
        db.OrdensExpedienteEvento.Add(new() { Id = r.OperacaoId, TenantId = a.TenantId, OrdemExpedienteId = o.Id, Tipo = tipo, Hash = hash, Dados = Serialize(new DadosEvento(ops)),
            Motivo = r.Motivo?.Trim(), EstornoDeId = estorno, MovimentosEstoqueId = mov, UsuarioId = a.UsuarioId, CreatedAt = DateTime.Now,
            Snapshot = Serialize(new { o.Codigo, o.FilialId, o.OrdemExpedienteStatusId, o.Versao, o.CreatedBy, o.CreatedAt, o.AprovadoBy, o.AprovadoAt, o.FechadoBy, o.FechadoAt,
                Itens = o.Itens, Conferencias = cs }) });
        await db.SaveChangesAsync();
    }
    private async Task<bool> Repetida(ExpedienteAcesso a, int id, string hash, ExpedienteRequest r)
    {
        if (r.OperacaoId == Guid.Empty) throw new ExpedienteException("Identifique a operação para impedir duplicidade.");
        var anterior = await db.OrdensExpedienteEvento.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.Id == r.OperacaoId);
        if (anterior == null) return false;
        if (anterior.OrdemExpedienteId != id || anterior.Hash != hash) throw new ExpedienteException("Esta operação já foi usada com outros dados.", 409);
        return true;
    }
    private async Task PrepararItens(ExpedienteAcesso a, OrdensExpediente o, ExpedienteRequest r)
    {
        if (r.Itens.Count > 500 || r.Itens.Select(x => (x.SecaoId, x.InsumoId)).Distinct().Count() != r.Itens.Count) throw new ExpedienteException("Informe até 500 itens, sem repetir o insumo na mesma seção.");
        db.OrdensExpedienteItem.RemoveRange(o.Itens); o.Itens.Clear();
        var cs = await db.OrdensExpedienteSecao.Where(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id).ToListAsync(); db.OrdensExpedienteSecao.RemoveRange(cs);
        await db.SaveChangesAsync();
        var carry = await db.SecoesSaldos.Where(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.Quantidade > 0).ToListAsync();
        foreach (var s in carry) {
            var item = await Item(a, o, s.SecaoId, s.InsumoId); item.SaldoInicial = s.Quantidade; item.CustoMedio = s.CustoMedio;
        }
        // Persistir os vínculos evita inserir duas conferências para a mesma seção.
        await db.SaveChangesAsync();
        foreach (var dto in r.Itens) { Quantidade(dto.Quantidade); var i = await Item(a, o, dto.SecaoId, dto.InsumoId); i.Solicitado = dto.Quantidade; await db.SaveChangesAsync(); }
        if (o.Itens.Count == 0) throw new ExpedienteException("Inclua ao menos um insumo ou uma seção com saldo anterior.");
    }
    public async Task<int> Criar(ExpedienteAcesso a, ExpedienteRequest r)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await secoes.ValidarFilial(a, r.FilialId);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({a.TenantId}, {r.FilialId})");
        var hash = Hash("Criacao", r);
        if (r.OperacaoId == Guid.Empty) throw new ExpedienteException("Identifique a operação.");
        var anterior = await db.OrdensExpedienteEvento.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.Id == r.OperacaoId);
        if (anterior != null) {
            if (anterior.Tipo != "Criacao" || anterior.Hash != hash) throw new ExpedienteException("Operação já utilizada.", 409);
            return anterior.OrdemExpedienteId;
        }
        var aberta = await Scope(a).SingleOrDefaultAsync(x => x.FilialId == r.FilialId && (x.OrdemExpedienteStatusId == 1 || x.OrdemExpedienteStatusId == 2));
        if (aberta != null) throw new ExpedienteException($"A OE {aberta.Codigo} está aberta nesta filial. Feche ou cancele a pendente antes de criar outra.", 409);
        if (r.Observacao?.Length > 2000) throw new ExpedienteException("Observação limitada a 2000 caracteres.");
        var o = new OrdensExpediente { TenantId = a.TenantId, FilialId = r.FilialId, Observacao = r.Observacao?.Trim(), CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId };
        db.OrdensExpediente.Add(o); await db.SaveChangesAsync(); await PrepararItens(a, o, r);
        await Evento(a, o, "Criacao", r, hash, new()); await tx.CommitAsync(); return o.Id;
    }

    private async Task Aplicar(ExpedienteAcesso a, OrdensExpediente o, Operacao op, int sinal)
    {
        Quantidade(op.Quantidade);
        var item = await Item(a, o, op.SecaoId, op.InsumoId);
        var saldo = await Saldo(a, o, op.SecaoId, op.InsumoId);
        var q = op.Quantidade * sinal;
        switch (op.Tipo)
        {
            case "Abastecimento": AlterarSaldo(saldo, q, op.Custo); item.Abastecimentos += q; break;
            case "Devolucao": AlterarSaldo(saldo, -q, op.Custo); item.Devolucoes += q; break;
            case "Perda": AlterarSaldo(saldo, -q, op.Custo); item.Perdas += q; break;
            case "Transferencia":
                if (op.DestinoSecaoId == null || op.DestinoSecaoId == op.SecaoId) throw new ExpedienteException("Selecione outra seção de destino.");
                var destino = await Item(a, o, op.DestinoSecaoId.Value, op.InsumoId);
                var saldoDestino = await Saldo(a, o, op.DestinoSecaoId.Value, op.InsumoId);
                AlterarSaldo(saldo, -q, op.Custo); AlterarSaldo(saldoDestino, q, op.Custo);
                item.TransferenciasEnviadas += q; destino.TransferenciasRecebidas += q;
                destino.CustoMedio = saldoDestino.CustoMedio;
                break;
            default: throw new ExpedienteException("Operação inválida.");
        }
        if (Disponivel(item) < 0) throw new ExpedienteException("A operação ultrapassa o disponível da seção.", 409);
        item.CustoMedio = saldo.CustoMedio;
    }
    public async Task Executar(ExpedienteAcesso a, int id, string acao, ExpedienteRequest r)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var o = await Bloquear(a, id); var hash = Hash(acao, r);
        if (await Repetida(a, id, hash, r)) { await tx.CommitAsync(); return; }
        if (r.FilialId != o.FilialId) throw new ExpedienteException("A filial informada não corresponde à OE.", 403);
        if (o.Versao != r.Versao) throw new ExpedienteException("A OE foi alterada. Atualize os dados antes de continuar.", 409);
        if (o.OrdemExpedienteStatusId is 3 or 4 && acao != "Ajuste") throw new ExpedienteException("A OE foi encerrada e está disponível apenas para consulta e ajustes vinculados.", 409);
        var ops = new List<Operacao>(); int? movimento = null; Guid? estorno = null;
        if (acao is "Edicao" or "Cancelamento" or "Aprovacao")
        {
            if (o.OrdemExpedienteStatusId != 1) throw new ExpedienteException("A ação exige uma OE pendente.", 409);
            if (acao != "Aprovacao" && o.CreatedBy != a.UsuarioId && !a.Aprovar) throw new ExpedienteException("Somente o criador ou um aprovador pode alterar esta OE.", 403);
            if (acao == "Cancelamento") { Motivo(r); o.OrdemExpedienteStatusId = 4; o.FechadoAt = DateTime.Now; o.FechadoBy = a.UsuarioId; }
            if (acao == "Edicao") {
                if (r.Observacao?.Length > 2000) throw new ExpedienteException("Observação limitada a 2000 caracteres.");
                await PrepararItens(a, o, r); o.Observacao = r.Observacao?.Trim();
            }
            if (acao == "Aprovacao")
            {
                Gestor(a);
                if (r.Itens.Count != o.Itens.Count || r.Itens.Select(x => (x.SecaoId, x.InsumoId)).Distinct().Count() != r.Itens.Count ||
                    r.Itens.Any(x => !o.Itens.Any(i => i.SecaoId == x.SecaoId && i.InsumoId == x.InsumoId))) throw new ExpedienteException("Confirme as quantidades de todos os itens da OE.");
                var solicitados = o.Itens.Where(x => x.Solicitado > 0).Select(x => new ExpedienteItemRequest { SecaoId = x.SecaoId, InsumoId = x.InsumoId, Quantidade = x.Solicitado }).ToList();
                // Recarrega a permanência atual, inclusive ajustes realizados após a criação da pendente.
                await PrepararItens(a, o, new() { Itens = solicitados });
                foreach (var dto in r.Itens)
                {
                    Quantidade(dto.Quantidade, true);
                    var i = o.Itens.SingleOrDefault(x => x.SecaoId == dto.SecaoId && x.InsumoId == dto.InsumoId);
                    if (i == null) { if (dto.Quantidade != 0) throw new ExpedienteException("O saldo inicial mudou. Atualize a OE.", 409); continue; }
                    if (dto.Quantidade > i.Solicitado) throw new ExpedienteException("A quantidade atendida não pode superar a solicitada.");
                    i.Atendido = dto.Quantidade; i.Falta = i.Solicitado - i.Atendido;
                    if (i.Atendido > 0) { var stock = await Estoque(a, o, i.InsumoId); ops.Add(new("Abastecimento", i.SecaoId, i.InsumoId, i.Atendido, stock?.CustoMedio ?? 0)); }
                }
                o.OrdemExpedienteStatusId = 2; o.AprovadoAt = DateTime.Now; o.AprovadoBy = a.UsuarioId;
                foreach (var op in ops) await Aplicar(a, o, op, 1);
                movimento = await Movimento(a, o, ops, false, $"Abastecimento inicial da OE {o.Codigo}", true);
            }
        }
        else if (acao == "Ajuste")
        {
            Gestor(a); Motivo(r); Quantidade(r.Quantidade, signed: true);
            if (o.OrdemExpedienteStatusId != 3) throw new ExpedienteException("Ajustes vinculados são permitidos somente para OE fechada.");
            if (!o.Itens.Any(x => x.InsumoId == r.InsumoId && (r.Local == "Estoque" || x.SecaoId == r.SecaoId))) throw new ExpedienteException("Selecione um item desta OE para o ajuste.");
            if (r.Local == "Estoque")
            {
                var stock = await Estoque(a, o, r.InsumoId);
                var custo = stock?.CustoMedio ?? o.Itens.First(x => x.InsumoId == r.InsumoId).CustoMedio;
                ops.Add(new("AjusteEstoque", 0, r.InsumoId, r.Quantidade, custo));
                movimento = await Movimento(a, o, ops.Select(x => x with { Quantidade = Math.Abs(x.Quantidade) }), r.Quantidade > 0, $"Ajuste vinculado à OE {o.Codigo}: {r.Motivo}");
            }
            else if (r.Local == "Secao")
            {
                if (!await db.Secoes.AnyAsync(x => x.TenantId == a.TenantId && x.FilialId == o.FilialId && x.Id == r.SecaoId && x.IsActive)) throw new ExpedienteException("Seção indisponível para ajuste.");
                var saldo = await Saldo(a, o, r.SecaoId, r.InsumoId);
                var atual = await Scope(a).Include(x => x.Itens).SingleOrDefaultAsync(x => x.FilialId == o.FilialId && (x.OrdemExpedienteStatusId == 1 || x.OrdemExpedienteStatusId == 2));
                if (atual?.OrdemExpedienteStatusId == 2)
                {
                    var itemAtual = await Item(a, atual, r.SecaoId, r.InsumoId); itemAtual.Ajustes += r.Quantidade;
                    atual.Versao++; atual.UpdatedAt = DateTime.Now; atual.UpdatedBy = a.UsuarioId;
                }
                AlterarSaldo(saldo, r.Quantidade, saldo.CustoMedio);
                ops.Add(new("AjusteSecao", r.SecaoId, r.InsumoId, r.Quantidade, saldo.CustoMedio));
                if (atual?.OrdemExpedienteStatusId == 2)
                    await Evento(a, atual, "AjusteSaldoAnterior", new() { OperacaoId = Guid.NewGuid(), Motivo = $"Ajuste da OE {o.Codigo}: {r.Motivo}" }, hash, ops);
            }
            else throw new ExpedienteException("Informe Estoque ou Secao como local do ajuste.");
        }
        else
        {
            if (o.OrdemExpedienteStatusId != 2) throw new ExpedienteException("A OE precisa estar em andamento.", 409);
            if (acao is "Abastecimento" or "Transferencia" or "Devolucao" or "Perda")
            {
                Quantidade(r.Quantidade);
                if (acao == "Perda") Motivo(r);
                var item = await Item(a, o, r.SecaoId, r.InsumoId);
                var custo = acao == "Abastecimento" ? (await Estoque(a, o, r.InsumoId))?.CustoMedio ?? 0 : (await Saldo(a, o, r.SecaoId, r.InsumoId)).CustoMedio;
                var op = new Operacao(acao, r.SecaoId, r.InsumoId, r.Quantidade, custo, r.DestinoSecaoId);
                await Aplicar(a, o, op, 1); ops.Add(op);
                if (acao is "Abastecimento" or "Devolucao") movimento = await Movimento(a, o, ops, acao == "Devolucao", $"{acao} da OE {o.Codigo}");
            }
            else if (acao == "Estorno")
            {
                Gestor(a); Motivo(r);
                var original = await db.OrdensExpedienteEvento.SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id && x.Id == r.EventoId)
                    ?? throw new ExpedienteException("Operação não encontrada.");
                if (original.Tipo is not ("Abastecimento" or "Devolucao" or "Perda" or "Transferencia")) throw new ExpedienteException("Esta operação não permite estorno.");
                if (await db.OrdensExpedienteEvento.AnyAsync(x => x.TenantId == a.TenantId && x.EstornoDeId == original.Id)) throw new ExpedienteException("A operação já foi estornada.", 409);
                ops = JsonSerializer.Deserialize<DadosEvento>(original.Dados, Json)!.Operacoes;
                foreach (var op in ops.AsEnumerable().Reverse()) await Aplicar(a, o, op, -1);
                if (original.Tipo is "Abastecimento" or "Devolucao") movimento = await Movimento(a, o, ops, original.Tipo == "Abastecimento", $"Estorno de {original.Tipo} da OE {o.Codigo}: {r.Motivo}");
                estorno = original.Id;
            }
            else if (acao is "Conferencia" or "Reabertura")
            {
                var c = await db.OrdensExpedienteSecao.SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id && x.SecaoId == r.SecaoId)
                    ?? throw new ExpedienteException("A seção não participa desta OE.");
                var itens = o.Itens.Where(x => x.SecaoId == r.SecaoId).ToList();
                if (acao == "Reabertura")
                {
                    Gestor(a); Motivo(r);
                    if (!c.Conferida) throw new ExpedienteException("A seção já está aberta.");
                    c.Conferida = false; c.ConferidaAt = null; c.ConferidaBy = null;
                    foreach (var i in itens) { i.DevolucaoFinal = null; i.Permanencia = null; i.PerdaFinal = null; i.MotivoPerdaFinal = null; }
                }
                else
                {
                    if (c.Conferida) throw new ExpedienteException("A seção já foi conferida.", 409);
                    if (r.Conferencia.Count != itens.Count || r.Conferencia.Select(x => x.ItemId).Distinct().Count() != itens.Count) throw new ExpedienteException("Confira todos os insumos da seção, sem repetições.");
                    foreach (var dto in r.Conferencia)
                    {
                        var i = itens.SingleOrDefault(x => x.Id == dto.ItemId) ?? throw new ExpedienteException("Item de outra seção.");
                        if (dto.Devolucao == null || dto.Permanencia == null || dto.Perda == null) throw new ExpedienteException("Informe devolução adicional, permanência e perda adicional para cada insumo, inclusive zero.");
                        Quantidade(dto.Devolucao.Value, true); Quantidade(dto.Permanencia.Value, true); Quantidade(dto.Perda.Value, true);
                        if (dto.Perda > 0 && (string.IsNullOrWhiteSpace(dto.Motivo) || dto.Motivo.Length > 1000)) throw new ExpedienteException("Informe o motivo de cada perda.");
                        if (dto.Devolucao + dto.Permanencia + dto.Perda > Disponivel(i)) throw new ExpedienteException("Devolução, permanência e perda não podem superar o disponível.");
                        i.DevolucaoFinal = dto.Devolucao; i.Permanencia = dto.Permanencia; i.PerdaFinal = dto.Perda; i.MotivoPerdaFinal = dto.Motivo?.Trim();
                    }
                    c.Conferida = true; c.ConferidaAt = DateTime.Now; c.ConferidaBy = a.UsuarioId;
                }
            }
            else if (acao == "Fechamento")
            {
                Gestor(a);
                var cs = await db.OrdensExpedienteSecao.Where(x => x.TenantId == a.TenantId && x.OrdemExpedienteId == o.Id).ToListAsync();
                if (cs.Count == 0 || cs.Any(x => !x.Conferida)) throw new ExpedienteException("Todas as seções precisam prestar contas antes do fechamento.", 409);
                foreach (var i in o.Itens)
                {
                    if (i.DevolucaoFinal == null || i.Permanencia == null || i.PerdaFinal == null) throw new ExpedienteException("Existe item sem conferência.");
                    i.Consumo = Disponivel(i) - i.DevolucaoFinal - i.Permanencia - i.PerdaFinal;
                    if (i.Consumo < 0) throw new ExpedienteException("A conferência resulta em consumo negativo.");
                    var saldo = await Saldo(a, o, i.SecaoId, i.InsumoId);
                    if (saldo.Quantidade != Disponivel(i)) throw new ExpedienteException("O saldo da seção diverge da OE. Revise a conferência.", 409);
                    if (i.DevolucaoFinal > 0) ops.Add(new("DevolucaoFechamento", i.SecaoId, i.InsumoId, i.DevolucaoFinal.Value, saldo.CustoMedio));
                    saldo.Quantidade = i.Permanencia.Value;
                }
                movimento = await Movimento(a, o, ops, true, $"Devoluções do fechamento da OE {o.Codigo}");
                o.OrdemExpedienteStatusId = 3; o.FechadoAt = DateTime.Now; o.FechadoBy = a.UsuarioId;
            }
            else throw new ExpedienteException("Ação não encontrada.", 404);
        }
        o.Versao++; o.UpdatedAt = DateTime.Now; o.UpdatedBy = a.UsuarioId;
        await Evento(a, o, acao, r, hash, ops, movimento, estorno);
        await tx.CommitAsync();
    }
}
