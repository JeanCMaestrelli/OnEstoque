using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Services;
using System.Security.Claims;

namespace OnEstoque.Controllers;

[ApiController, Authorize]
[Route("api/[controller]/tenant/{tenantId:int}")]
public sealed class PainelController(AppDbContext db) : ControllerBase
{
    private bool Ler(string tela) => bool.TryParse(User.FindFirstValue($"{tela}_Ler"), out var permitido) && permitido;
    private bool AprovaOC => bool.TryParse(User.FindFirstValue("AprovaOC"), out var permitido) && permitido;
    private bool AprovaOE => bool.TryParse(User.FindFirstValue("AprovaOE"), out var permitido) && permitido;

    [HttpGet("filiais")]
    public async Task<IActionResult> Filiais(int tenantId, CancellationToken ct)
    {
        var acesso = OrdemCompraAcesso.FromClaims(User);
        return Ok(await db.Filiais.AsNoTracking()
            .Where(x => x.TenantId == acesso.TenantId && !x.Deleted && x.IsActive && (acesso.VerFiliais || x.Id == acesso.FilialId))
            .OrderBy(x => x.NomeFantasia).Select(x => new { x.Id, Nome = x.NomeFantasia }).ToListAsync(ct));
    }

    [HttpGet("filial/{filialId:int}")]
    public async Task<IActionResult> Resumo(int tenantId, int filialId, CancellationToken ct)
    {
        var acesso = OrdemCompraAcesso.FromClaims(User);
        if (!acesso.PermiteFilial(filialId) || !await db.Filiais.AnyAsync(x => x.TenantId == acesso.TenantId && x.Id == filialId && !x.Deleted && x.IsActive, ct))
            return Forbid();
        // Cada bloco exige a mesma permissão de leitura da tela de origem.
        var estoque = Ler("CAD_ESTOQUE");
        var movimentos = Ler("CAD_MOVIMENTOS_ESTOQUE");
        var compras = Ler("CAD_OC") || AprovaOC;
        var expedientes = Ler("CAD_OE") || AprovaOE;
        object? estoqueResumo = null, movimentosResumo = null, comprasResumo = null, expedientesResumo = null;
        if (estoque)
        {
            var saldos = await (from ins in db.Insumos.AsNoTracking()
                join un in db.UnidadesMedidas on new { ins.TenantId, Id = ins.UnidadeMedidaId } equals new { un.TenantId, un.Id }
                join saldo in db.EstoquesFiliais.Where(x => x.TenantId == acesso.TenantId && x.FilialId == filialId && !x.Deleted && x.IsActive)
                    on new { ins.TenantId, InsumoId = ins.Id } equals new { saldo.TenantId, saldo.InsumoId }
                where ins.TenantId == acesso.TenantId && !ins.Deleted && ins.IsActive && !un.Deleted && un.IsActive
                select new { ins.Codigo, ins.Nome, Unidade = un.UnMedida, saldo.QuantidadeAtual, saldo.EstoqueMinimo, saldo.EstoqueIdeal }).ToListAsync(ct);
            var indicadores = saldos.Select(x => new { x.Codigo, x.Nome, x.Unidade, x.QuantidadeAtual, x.EstoqueMinimo, x.EstoqueIdeal,
                StatusId = EstoqueIndicador.Calcular(x.QuantidadeAtual, x.EstoqueMinimo, x.EstoqueIdeal) }).ToList();
            estoqueResumo = new { Criticos = indicadores.Count(x => x.StatusId == 3), Atencao = indicadores.Count(x => x.StatusId == 2),
                Total = indicadores.Count, Reposicao = indicadores.Where(x => x.StatusId != 1).OrderByDescending(x => x.StatusId)
                    .ThenBy(x => x.QuantidadeAtual).ThenBy(x => x.Nome).Take(10).ToList() };
        }
        if (movimentos)
        {
            var pendentes = db.MovimentosEstoque.AsNoTracking().Where(x => x.TenantId == acesso.TenantId && !x.Deleted && x.FilialId == filialId && x.AprovStatusId == 1);
            movimentosResumo = new { Pendentes = await pendentes.CountAsync(ct), Itens = await pendentes.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
                .Select(x => new { x.Id, x.Codigo, x.CreatedAt }).Take(5).ToListAsync(ct) };
        }
        if (compras)
        {
            var abertas = db.OrdensCompra.AsNoTracking().Where(x => x.TenantId == acesso.TenantId && !x.Deleted && x.FilialId == filialId && x.FechadoAt == null);
            comprasResumo = new { Pendentes = await abertas.CountAsync(x => x.OrdemCompraStatusId == 1, ct),
                AReceber = await abertas.CountAsync(x => x.OrdemCompraStatusId == 2, ct),
                Itens = await abertas.Where(x => x.OrdemCompraStatusId == 1 || x.OrdemCompraStatusId == 2).OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
                    .Select(x => new { x.Id, x.Codigo, x.CreatedAt, StatusId = x.OrdemCompraStatusId }).Take(5).ToListAsync(ct) };
        }
        if (expedientes)
        {
            var abertas = db.OrdensExpediente.AsNoTracking().Where(x => x.TenantId == acesso.TenantId && !x.Deleted && x.FilialId == filialId &&
                (x.OrdemExpedienteStatusId == 1 || x.OrdemExpedienteStatusId == 2));
            expedientesResumo = new {
                Pendentes = await abertas.CountAsync(x => x.OrdemExpedienteStatusId == 1, ct),
                EmAndamento = await abertas.CountAsync(x => x.OrdemExpedienteStatusId == 2, ct),
                Itens = await abertas.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id).Select(x => new {
                    x.Id, x.Codigo, x.CreatedAt, x.AprovadoAt, StatusId = x.OrdemExpedienteStatusId,
                    TotalSecoes = db.OrdensExpedienteSecao.Count(s => s.TenantId == acesso.TenantId && s.OrdemExpedienteId == x.Id),
                    SecoesConferidas = db.OrdensExpedienteSecao.Count(s => s.TenantId == acesso.TenantId && s.OrdemExpedienteId == x.Id && s.Conferida)
                }).Take(5).ToListAsync(ct)
            };
        }
        return Ok(new { Estoque = estoqueResumo, Movimentos = movimentosResumo, Compras = comprasResumo, Expedientes = expedientesResumo, AtualizadoEm = DateTimeOffset.Now });
    }
}
