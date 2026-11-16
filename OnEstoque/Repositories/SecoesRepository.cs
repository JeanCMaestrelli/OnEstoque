using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Dto;
using OnEstoque.Models;
using OnEstoque.Services;
using System.Text.Json;

namespace OnEstoque.Repositories;

public sealed class SecoesRepository(AppDbContext db)
{
    public async Task ValidarFilial(ExpedienteAcesso a, int filial)
    {
        if (!a.PermiteFilial(filial) || !await db.Filiais.AnyAsync(x => x.TenantId == a.TenantId && x.Id == filial && x.IsActive))
            throw new ExpedienteException("Filial não disponível para este usuário.", 403);
    }
    public async Task<object> Lista(ExpedienteAcesso a, int filial)
    {
        await ValidarFilial(a, filial);
        return await db.Secoes.AsNoTracking().Where(x => x.TenantId == a.TenantId && x.FilialId == filial)
            .OrderBy(x => x.Descricao).Select(x => new { x.Id, x.Codigo, x.FilialId, x.Descricao, x.IsActive,
                TemSaldo = db.SecoesSaldos.Any(s => s.TenantId == a.TenantId && s.SecaoId == x.Id && s.Quantidade > 0),
                EmExpediente = db.OrdensExpedienteSecao.Any(s => s.TenantId == a.TenantId && s.SecaoId == x.Id && db.OrdensExpediente.Any(o => o.TenantId == a.TenantId && o.Id == s.OrdemExpedienteId && (o.OrdemExpedienteStatusId == 1 || o.OrdemExpedienteStatusId == 2))) }).ToListAsync();
    }
    public async Task<object> Saldos(ExpedienteAcesso a, int filial)
    {
        await ValidarFilial(a, filial);
        return await (from s in db.SecoesSaldos.AsNoTracking()
            join sec in db.Secoes on new { s.TenantId, Id = s.SecaoId } equals new { sec.TenantId, sec.Id }
            join ins in db.Insumos.IgnoreQueryFilters() on new { s.TenantId, Id = s.InsumoId } equals new { ins.TenantId, ins.Id }
            join un in db.UnidadesMedidas.IgnoreQueryFilters() on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
            where s.TenantId == a.TenantId && s.FilialId == filial && !sec.Deleted && s.Quantidade > 0
            orderby sec.Descricao, ins.Nome
            select new { s.SecaoId, Secao = sec.Descricao, Insumo = ins.Nome, ins.Codigo, Unidade = un.UnMedida, s.Quantidade, s.CustoMedio }).ToListAsync();
    }
    public async Task<int> Salvar(ExpedienteAcesso a, int? id, SecaoSalvarRequest r, bool excluir = false)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        Secoes? sec = id.HasValue ? await db.Secoes.SingleOrDefaultAsync(x => x.TenantId == a.TenantId && x.Id == id && (a.VerFiliais || x.FilialId == a.FilialId)) : null;
        if (id.HasValue && sec == null) throw new ExpedienteException("Seção não encontrada.", 404);
        var filial = sec?.FilialId ?? r.FilialId;
        await ValidarFilial(a, filial);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({a.TenantId}, {filial})");
        if (sec != null) await db.Entry(sec).ReloadAsync();
        if (sec?.Deleted == true) throw new ExpedienteException("Seção não encontrada.", 404);
        if (sec != null && r.FilialId != 0 && r.FilialId != filial) throw new ExpedienteException("A filial de uma seção não pode ser alterada.");
        var descricao = r.Descricao.Trim();
        if (!excluir && (descricao.Length == 0 || descricao.Length > 120)) throw new ExpedienteException("Informe a descrição da seção com até 120 caracteres.");
        if (!excluir && await db.Secoes.AnyAsync(x => x.TenantId == a.TenantId && x.FilialId == filial && x.Id != (id ?? 0) && x.Descricao.ToLower() == descricao.ToLower()))
            throw new ExpedienteException("Já existe uma seção com esta descrição na filial.", 409);
        if (sec != null && (excluir || !r.IsActive))
        {
            if (await db.SecoesSaldos.AnyAsync(x => x.TenantId == a.TenantId && x.SecaoId == sec.Id && x.Quantidade > 0) ||
                await db.OrdensExpedienteSecao.AnyAsync(x => x.TenantId == a.TenantId && x.SecaoId == sec.Id && db.OrdensExpediente.Any(o => o.TenantId == a.TenantId && o.Id == x.OrdemExpedienteId && (o.OrdemExpedienteStatusId == 1 || o.OrdemExpedienteStatusId == 2))))
                throw new ExpedienteException("A seção possui saldo ou participa de uma OE aberta. Conclua o expediente e zere o saldo antes de inativar ou excluir.", 409);
        }
        if (sec == null) { sec = new() { TenantId = a.TenantId, FilialId = filial, CreatedAt = DateTime.Now, CreatedBy = a.UsuarioId }; db.Secoes.Add(sec); }
        if (excluir) sec.Deleted = true;
        else { sec.Descricao = descricao; sec.IsActive = r.IsActive; }
        sec.UpdatedAt = DateTime.Now; sec.UpdatedBy = a.UsuarioId;
        await db.SaveChangesAsync();
        db.SecoesHistorico.Add(new() { TenantId = a.TenantId, SecaoId = sec.Id, UsuarioId = a.UsuarioId, CreatedAt = DateTime.Now,
            Snapshot = JsonSerializer.Serialize(new { acao = excluir ? "Exclusao" : id.HasValue ? "Edicao" : "Criacao", sec.Descricao, sec.FilialId, sec.IsActive, sec.Deleted }) });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return sec.Id;
    }
}
