using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

namespace OnEstoque.Controllers;

[ApiController, Authorize]
[Route("api/[controller]/tenant/{tenantId:int}")]
public sealed class OrdensCompraController : ControllerBase
{
    private readonly IOrdensCompraRepository _repo;
    public OrdensCompraController(IOrdensCompraRepository repo) => _repo = repo;
    private OrdemCompraAcesso Acesso => OrdemCompraAcesso.FromClaims(User);

    private async Task<IActionResult> Executar(Func<Task<IActionResult>> action)
    {
        try { return await action(); }
        catch (OrdemCompraException ex) { return StatusCode(ex.StatusCode, ApiResponse.Fail(ex.Message)); }
        catch (DbUpdateConcurrencyException) { return Conflict(ApiResponse.Fail("A ordem foi alterada. Atualize os dados e tente novamente.")); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException p && p.SqlState is "23505" or "40001" or "40P01")
        { return Conflict(ApiResponse.Fail("Outra operação alterou os dados. Atualize a ordem antes de tentar novamente.")); }
        catch (PostgresException ex) when (ex.SqlState is "40001" or "40P01")
        { return Conflict(ApiResponse.Fail("Outra operação alterou os dados. Tente novamente.")); }
    }

    [HttpGet("opcoes")]
    public Task<IActionResult> Opcoes(int tenantId) => Executar(async () => Ok(await _repo.GetOpcoesAsync(Acesso)));

    [HttpGet("filial/{filialId:int}/fornecedor/{fornecedorId:int}/insumos")]
    public Task<IActionResult> Insumos(int tenantId, int filialId, int fornecedorId) => Executar(async () => Ok(await _repo.GetInsumosAsync(Acesso, filialId, fornecedorId)));

    [HttpGet("filial/{filialId:int}")]
    public Task<IActionResult> Lista(int tenantId, int filialId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] int? statusId = null, [FromQuery] bool incluirExcluidas = false)
        => Executar(async () => Ok(await _repo.GetListaAsync(Acesso, filialId, page, pageSize, statusId, incluirExcluidas)));

    [HttpGet("{id:int}")]
    public Task<IActionResult> Detalhe(int tenantId, int id, [FromQuery] bool incluirExcluidas = false) => Executar(async () => Ok(await _repo.GetAsync(Acesso, id, incluirExcluidas)));

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Criar(int tenantId, [FromBody] OrdemCompraSalvarRequest request) => Executar(async () =>
    {
        var id = await _repo.SalvarAsync(Acesso, null, request);
        return Ok(ApiResponse.Ok("Ordem de compra criada como pendente.", await _repo.GetAsync(Acesso, id)));
    });

    [HttpPut("{id:int}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Editar(int tenantId, int id, [FromBody] OrdemCompraSalvarRequest request) => Executar(async () =>
    {
        await _repo.SalvarAsync(Acesso, id, request);
        return Ok(ApiResponse.Ok("Ordem de compra atualizada.", await _repo.GetAsync(Acesso, id)));
    });

    [HttpPost("{id:int}/aprovar"), ValidateAntiForgeryToken]
    public Task<IActionResult> Aprovar(int tenantId, int id, [FromBody] OrdemCompraAcaoRequest request) => Executar(async () =>
    {
        await _repo.AprovarAsync(Acesso, id, request);
        return Ok(ApiResponse.Ok("Ordem aprovada e a receber.", await _repo.GetAsync(Acesso, id)));
    });

    [HttpPost("{id:int}/recebimentos"), ValidateAntiForgeryToken]
    public Task<IActionResult> Receber(int tenantId, int id, [FromBody] OrdemCompraReceberRequest request) => Executar(async () =>
    {
        await _repo.ReceberAsync(Acesso, id, request);
        return Ok(ApiResponse.Ok("Sessão de conferência salva.", await _repo.GetAsync(Acesso, id)));
    });

    [HttpPost("{id:int}/fechar"), ValidateAntiForgeryToken]
    public Task<IActionResult> Fechar(int tenantId, int id, [FromBody] OrdemCompraAcaoRequest request) => Encerrar(id, request, false);

    [HttpPost("{id:int}/cancelar"), ValidateAntiForgeryToken]
    public Task<IActionResult> Cancelar(int tenantId, int id, [FromBody] OrdemCompraAcaoRequest request) => Encerrar(id, request, true);

    private Task<IActionResult> Encerrar(int id, OrdemCompraAcaoRequest request, bool cancelar) => Executar(async () =>
    {
        await _repo.EncerrarAsync(Acesso, id, request, cancelar);
        return Ok(ApiResponse.Ok(cancelar ? "Ordem cancelada e encerrada." : "Ordem fechada.", await _repo.GetAsync(Acesso, id)));
    });

    [HttpDelete("{id:int}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Excluir(int tenantId, int id, [FromBody] OrdemCompraAcaoRequest request) => Executar(async () =>
    {
        await _repo.ExcluirAsync(Acesso, id, request);
        return Ok(ApiResponse.Ok("Ordem excluída."));
    });
}
