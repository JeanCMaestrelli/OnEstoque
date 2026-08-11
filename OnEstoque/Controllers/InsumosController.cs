using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class InsumosController : ControllerBase
{
    private readonly IInsumosRepository _repo;
    public InsumosController(IInsumosRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, int id, [FromBody] Insumos insumo)
    {
        if (insumo == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (insumo == null || id != insumo.Id || tenantId != insumo.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        await _repo.AddAsync(insumo);
        return Ok(ApiResponse.Ok("Insumo cadastrado com sucesso."));
    }

    [HttpGet("tenant/{tenantId}/id/{id}")]
    public async Task<IActionResult> Get(int tenantId, int id)
    {
        var p = await _repo.GetByIdAsync(tenantId, id);
        return p == null ? NotFound(ApiResponse.Ok("Perfil não encontrado.")) : Ok(p);
    }

    [HttpGet("tenant/{tenantId}")]
    public async Task<IActionResult> GetByTenant(int tenantId)
    {
        var list = await _repo.GetByTenantAsync(tenantId);
        return Ok(list);
    }

    [HttpPut("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, [FromBody] Insumos insumo)
    {
        if (insumo == null || id != insumo.Id || tenantId != insumo.TenantId)
            return BadRequest("Id/TenantId inválido ou payload inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Ok("Insumo não encontrado."));

        insumo.UpdatedAt = DateTime.Now;

        await _repo.UpdateAsync(insumo);
        return Ok(ApiResponse.Ok("Insumo atualizado com sucesso."));
    }

    [HttpDelete("tenant/{tenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id, int userid)
    {
        if (id <= 0 || tenantId <= 0 || userid <= 0)
            return BadRequest("Id/TenantId inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Fail("Insumo não encontrado para exclusão."));

        if (verificarRelacionamento(tenantId, id))
            return Conflict(ApiResponse.Fail("Não é possível remover, este insumo está associado a fornecedores."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.RemoveAsync(existing);
        return Ok("Insumo removido com sucesso.");
    }

    private bool verificarRelacionamento(int TenantId, int InsumoId)
    {
        var sql = @"
        SELECT 1
        FROM InsumosFornecedores 
        WHERE tenantid = @tenantId 
          AND InsumoId = @InsumoId
          AND Deleted = false
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { TenantId, InsumoId });
        if (res.Any())
            return true;

        return false;
    }
}
