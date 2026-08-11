using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class UnidadesMedidasController : ControllerBase
{
    private readonly IUnidadesMedidasRepository _repo;
    public UnidadesMedidasController(IUnidadesMedidasRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, int id, [FromBody] UnidadesMedidas unidadeMedida)
    {
        if (unidadeMedida == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (unidadeMedida == null || id != unidadeMedida.Id || tenantId != unidadeMedida.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        await _repo.AddAsync(unidadeMedida);
        return Ok(ApiResponse.Ok("Unidade de medida cadastrada com sucesso."));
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
    public async Task<IActionResult> Put(int tenantId, int id, [FromBody] UnidadesMedidas unidadeMedida)
    {
        if (unidadeMedida == null || id != unidadeMedida.Id || tenantId != unidadeMedida.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        var exists = await _repo.GetByIdAsync(tenantId, id);
        if (exists == null) return NotFound(ApiResponse.Ok("Unidade de medida não encontrada."));

        if (exists.IsActive && !unidadeMedida.IsActive)//unimed ativa no banco e estou tentando inativar
            if (verificarInumos(tenantId, id))//verificar se esta associado a algum insumo
                return BadRequest(ApiResponse.Fail("Não é possível inativar, esta unidade de medida está associada a insumos cadastrados."));

        unidadeMedida.UpdatedAt = DateTime.Now;
        await _repo.UpdateAsync(unidadeMedida);
        return Ok(ApiResponse.Ok("Unidade de medida editada com sucesso."));
    }

    private bool verificarInumos(int TenantId, int UniMedId)
    {
        var sql = @"
        SELECT 1
        FROM insumos 
        WHERE insumos.tenantid = @TenantId 
          AND insumos.unidademedidaid = @UniMedId
          AND insumos.deleted = false
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { TenantId, UniMedId });
        if (res.Any())
            return true;

        return false;
    }

    [HttpDelete("tenant/{tenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id, int userid)
    {
        if (id <= 0 || tenantId <= 0 || userid <= 0)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido."));

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Fail("Unidade de medida não encontrada para remoção."));

        var sql = @"
        SELECT 1
        FROM insumos u
        WHERE u.unidademedidaid = @unidadeMedidaId 
          AND u.tenantid = @tenantId 
          AND u.deleted = false
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { tenantId, unidadeMedidaId = id });

        if (res.Any())
            return BadRequest(ApiResponse.Fail("Não é possível remover, esta unidade de medida está associada a insumos cadastrados."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.RemoveAsync(existing);
        return Ok(ApiResponse.Ok("Unidade de medida removida com sucesso."));
    }
}
