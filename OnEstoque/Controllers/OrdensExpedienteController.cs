using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OnEstoque.Interfaces;
using OnEstoque.Dto;
using OnEstoque.Models;
using OnEstoque.Services;
namespace OnEstoque.Controllers;

[ApiController, Authorize, Route("api/[controller]/tenant/{tenantId:int}")]
public sealed class OrdensExpedienteController(IOrdensExpedienteRepository repo) : ControllerBase
{
    private ExpedienteAcesso Acesso => ExpedienteAcesso.FromClaims(User);
    internal static async Task<IActionResult> Tratar(ControllerBase c, Func<Task<IActionResult>> action)
    {
        try { return await action(); }
        catch (ExpedienteException e) { return c.StatusCode(e.StatusCode, ApiResponse.Fail(e.Message)); }
        catch (DbUpdateConcurrencyException) { return c.Conflict(ApiResponse.Fail("O registro foi alterado. Atualize os dados.")); }
        catch (DbUpdateException e) when (e.InnerException is PostgresException p && p.SqlState is "23505" or "40001" or "40P01")
        { return c.Conflict(ApiResponse.Fail("Outra operação alterou estes dados. Atualize antes de tentar novamente.")); }
        catch (PostgresException e) when (e.SqlState is "40001" or "40P01") { return c.Conflict(ApiResponse.Fail("Há outra operação nesta filial. Atualize e tente novamente.")); }
    }
    [HttpGet("opcoes")]
    public Task<IActionResult> Opcoes(int tenantId) => Tratar(this, async () => Ok(await repo.Opcoes(Acesso)));
    [HttpGet("filial/{filialId:int}/contexto")]
    public Task<IActionResult> Contexto(int tenantId, int filialId) => Tratar(this, async () => Ok(await repo.Contexto(Acesso, filialId)));
    [HttpGet("filial/{filialId:int}")]
    public Task<IActionResult> Lista(int tenantId, int filialId, int page = 1, int pageSize = 20, int? statusId = null) => Tratar(this, async () => Ok(await repo.Lista(Acesso, filialId, page, pageSize, statusId)));
    [HttpGet("{id:int}")]
    public Task<IActionResult> Detalhe(int tenantId, int id) => Tratar(this, async () => Ok(await repo.Detalhe(Acesso, id)));
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Criar(int tenantId, ExpedienteRequest r) => Tratar(this, async () => { var id = await repo.Criar(Acesso, r); return Ok(ApiResponse.Ok("OE criada como pendente.", await repo.Detalhe(Acesso, id))); });
    [HttpPost("{id:int}/{acao}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Operar(int tenantId, int id, string acao, ExpedienteRequest r) => Tratar(this, async () => {
        var acoes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["editar"] = "Edicao", ["aprovar"] = "Aprovacao", ["cancelar"] = "Cancelamento", ["abastecer"] = "Abastecimento", ["transferir"] = "Transferencia", ["devolver"] = "Devolucao", ["perda"] = "Perda", ["conferir"] = "Conferencia", ["reabrir"] = "Reabertura", ["fechar"] = "Fechamento", ["estornar"] = "Estorno", ["ajustar"] = "Ajuste" };
        if (!acoes.TryGetValue(acao, out var tipo)) return NotFound(ApiResponse.Fail("Ação não encontrada."));
        await repo.Executar(Acesso, id, tipo, r);
        return Ok(ApiResponse.Ok("Operação registrada com sucesso.", await repo.Detalhe(Acesso, id)));
    });
}
