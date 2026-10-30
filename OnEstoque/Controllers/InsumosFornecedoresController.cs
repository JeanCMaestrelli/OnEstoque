using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class InsumosFornecedoresController : ControllerBase
{
    private readonly IInsumosFornecedoresRepository _repo;
    public InsumosFornecedoresController(IInsumosFornecedoresRepository repo) => _repo = repo;



    [HttpPost("tenant/{tenantId}/id/{id}/fornecedor/{fornecedorID}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, int id, int fornecedorID,[FromBody] InsumosFornecedores insumoFornecedor)
    {
        if (insumoFornecedor == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (insumoFornecedor == null || id != insumoFornecedor.Id || tenantId != insumoFornecedor.TenantId || fornecedorID != insumoFornecedor.FornecedorId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        await _repo.AddAsync(insumoFornecedor);
        return Ok(ApiResponse.Ok("Insumo cadastrado com sucesso."));
    }



    [HttpGet("tenant/{tenantId}/insumoid/{id}")]
    public async Task<IActionResult> GetForncecedoresByInsumoIdAsync(int tenantId, int id)
    {
        var p = await _repo.GetForncecedoresByInsumoIdAsync(tenantId, id);
        return p == null ? NotFound(ApiResponse.Ok("Insumo não encontrado.")) : Ok(p);
    }



    [HttpGet("tenant/{tenantId}/fornecedor/{fornecedorID}")]
    public async Task<IActionResult> GetByTenant(int tenantId, int fornecedorID)
    {
        var list = await _repo.GetByTenantAsync(tenantId, fornecedorID);
        return Ok(list);
    }



    [HttpPut("tenant/{tenantId}/id/{id}/fornecedor/{fornecedorID}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, int fornecedorID, [FromBody] InsumosFornecedores insumoFornecedor)
    {
        if (insumoFornecedor == null || id != insumoFornecedor.Id || tenantId != insumoFornecedor.TenantId || fornecedorID != insumoFornecedor.FornecedorId)
            return BadRequest("Id/TenantId inválido ou payload inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id, fornecedorID);
        if (existing == null) return NotFound(ApiResponse.Ok("Insumo não encontrado."));

        insumoFornecedor.UpdatedAt = DateTime.Now;
        insumoFornecedor.CreatedAt = existing.CreatedAt;

        await _repo.UpdateAsync(insumoFornecedor);
        return Ok(ApiResponse.Ok("Insumo editado com sucesso."));
    }




    [HttpDelete("tenant/{tenantId}/id/{id}/fornecedor/{fornecedorID}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id,int fornecedorID, int userid)
    {
        if (id <= 0 || tenantId <= 0 || userid <= 0)
            return BadRequest("Id/TenantId inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id, fornecedorID);
        if (existing == null) return NotFound(ApiResponse.Fail("Insumo não encontrado para exclusão."));

        if (verificarRelacionamento(tenantId, existing.InsumoId))
            return BadRequest(ApiResponse.Fail("Não é possível remover, este item está sendo utilizado em registros do sistema."));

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
        FROM estoquesfiliais 
        WHERE tenantid = @tenantId 
          AND InsumoId = @InsumoId
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { TenantId, InsumoId });
        if (res.Any())
            return true;

        return false;
    }
}
