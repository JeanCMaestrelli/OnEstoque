using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class PerfisController : ControllerBase
{
    private readonly IPerfisRepository _repo;
    public PerfisController(IPerfisRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, int id, [FromBody] Perfis perfil)
    {
        if (perfil == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (perfil == null || id != perfil.Id || tenantId != perfil.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        await _repo.AddAsync(perfil);
        return Ok(ApiResponse.Ok("Perfil cadastrado com sucesso."));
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
    public async Task<IActionResult> Put(int tenantId, int id, [FromBody] Perfis perfil)
    {
        if (perfil == null || id != perfil.Id || tenantId != perfil.TenantId)
            return BadRequest("Id/TenantId inválido ou payload inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Ok("Perfil não encontrado."));

        if (existing.IsActive && !perfil.IsActive)//perfil ativo no banco e estou tentando inativar
            if (verificarUsuarios(tenantId, id))//verificar se esta associado a algum usuário
                return BadRequest(ApiResponse.Fail("Não é possível inativar, este perfil está associado a usuários ativos."));

        perfil.UpdatedAt = DateTime.Now;

        await _repo.UpdateAsync(perfil);
        return Ok(ApiResponse.Ok("Perfil atualizado com sucesso."));
    }

    private bool verificarUsuarios(int TenantId, int PerfilId)
    {
        var sql = @"
        SELECT 1
        FROM usuarios 
        WHERE usuarios.tenantid = @TenantId 
          AND usuarios.perfilid = @PerfilId
          AND usuarios.deleted = false
          AND usuarios.isactive = true
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { TenantId, PerfilId });
        if (res.Any())
            return true;

        return false;
    }

    [HttpDelete("tenant/{tenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id, int userid)
    {
        if (id <= 0 || tenantId <= 0 || userid <= 0)
            return BadRequest("Id/TenantId inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Fail("Perfil não encontrado para remoção."));

        var sql = @"
        SELECT 1
        FROM usuarios u
        WHERE u.perfilid = @perfilId 
          AND u.tenantid = @tenantId 
          AND u.deleted = false
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { tenantId, perfilId = id });

        if (res.Any())
            return BadRequest(ApiResponse.Fail("Não é possível remover, este perfil está associado a usuários."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.RemoveAsync(existing);
        return Ok("Perfil removido com sucesso.");
    }
}
