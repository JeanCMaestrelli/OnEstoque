using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class FiliaisController : ControllerBase
{
    private readonly IFiliaisRepository _repo;
    public FiliaisController(IFiliaisRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, [FromBody] Filiais filial)
    {
        if (filial == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (tenantId != filial.TenantId)
            return BadRequest(ApiResponse.Fail("TenantId inválido ou payload inválido."));

        if (string.IsNullOrWhiteSpace(filial.NomeFantasia)) return BadRequest(ApiResponse.Fail("NomeFantasia é obrigatório."));
        if (string.IsNullOrWhiteSpace(filial.RazaoSocial)) return BadRequest(ApiResponse.Fail("Razão Social é obrigatório."));
        if (string.IsNullOrWhiteSpace(filial.Cnpj)) return BadRequest(ApiResponse.Fail("CNPJ é obrigatório."));

        var existing = await _repo.GetByCnpjAsync(tenantId, filial.Cnpj);
        if (existing != null) return BadRequest(ApiResponse.Fail("Este CNPJ já está em uso."));

        await _repo.AddAsync(filial);
        return Created();
    }

    [HttpGet("tenant/{tenantId}/id/{id}")]
    public async Task<IActionResult> Get(int tenantId, int id)
    {
        var f = await _repo.GetByIdAsync(tenantId,id);
        return f == null ? NotFound(ApiResponse.Fail("Filial não encontrada.")) : Ok(f);
    }

    [HttpGet("tenant/{tenantId}")]
    public async Task<IActionResult> GetByTenant(int tenantId)
    {
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("Tenant inválido."));
        var list = await _repo.GetAllByTenantAsync(tenantId);
        return Ok(list);
    }

    [HttpPut("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, [FromBody] Filiais filial)
    {
        if (filial == null || tenantId <= 0 || id <= 0) 
            return BadRequest(ApiResponse.Fail("Id inválido ou payload inválido."));
        if (filial == null || id != filial.Id || tenantId != filial.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));


        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) 
            return NotFound(ApiResponse.Fail("Filial não encontrada."));

        if (filial.Matriz)
        {
            var mtz = await _repo.GetByMatrizAsync(tenantId);
            if (mtz != null && mtz.Matriz && mtz.Id != filial.Id)
                return BadRequest(ApiResponse.Fail($"Já existe uma filial definida como Matriz, Filial: {mtz.NomeFantasia} ."));
        }

        // garantir tenant consistente
        if (existing.TenantId != filial.TenantId) 
            return BadRequest(new { message = "Não é permitido alterar TenantId da filial." });

        await _repo.UpdateAsync(filial);
        return Ok(ApiResponse.Ok("Filial atualizada com sucesso."));
    }

    [HttpDelete("tenant/{tenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id, int userid)
    {
        if (id <= 0 || tenantId <= 0 || userid <= 0)
            return BadRequest(ApiResponse.Fail("Id/TenantId/UserId inválido."));

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null)
            return NotFound(ApiResponse.Fail("Filial não encontrada."));

        var sql = @"
        SELECT 1
        FROM usuarios u
        WHERE u.filialid = @filialId 
          AND u.tenantid = @tenantId 
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { tenantId, filialId = id });

        if (res.Any())
            return BadRequest(ApiResponse.Fail("Não é possível remover, esta filial está associada a usuários ativos."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.UpdateAsync(existing);

        return Ok(ApiResponse.Ok("Filial inativada com sucesso."));
    }

}
