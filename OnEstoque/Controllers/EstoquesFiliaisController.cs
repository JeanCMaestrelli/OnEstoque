using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class EstoquesFiliaisController : ControllerBase
{
    private readonly IEstoquesFiliaisRepository _repo;
    public EstoquesFiliaisController(IEstoquesFiliaisRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/id/{id}/filial/{filialId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, int id, int filialId, [FromBody] EstoquesFiliais estoquesFiliais)
    {
        if (estoquesFiliais == null) return BadRequest(ApiResponse.Fail("Payload inválido."));
        if (tenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));
        if (filialId <= 0) return BadRequest(ApiResponse.Fail("FilialId é obrigatório."));
        if (estoquesFiliais == null || id != estoquesFiliais.Id || tenantId != estoquesFiliais.TenantId || filialId != estoquesFiliais.FilialId)
            return BadRequest(ApiResponse.Fail("Id/TenantId/FilialId inválido ou payload inválido."));

        estoquesFiliais.CustoTotal = estoquesFiliais.CustoMedio * estoquesFiliais.QuantidadeAtual;
        await _repo.AddAsync(estoquesFiliais);
        return Ok(ApiResponse.Ok("Insumo cadastrado com sucesso."));
    }

    [HttpGet("tenant/{tenantId}/id/{id}/filial/{filialId}")]
    public async Task<IActionResult> Get(int tenantId, int id, int filialId)
    {
        var p = await _repo.GetByIdAsync(tenantId, id);
        return p == null ? NotFound(ApiResponse.Fail("Insumo não encontrado no estoque.")) : Ok(p);
    }


    [HttpGet("tenant/{tenantId}/status")]
    public async Task<IActionResult> GetStatusEstoque(int tenantId)
    {
        var p = await _repo.GetStatusEstoque(tenantId);
        return p == null ? NotFound(ApiResponse.Fail("Status não encontrado.")) : Ok(p);
    }

    [HttpGet("tenant/{tenantId}/filial/{filialId}/page/{page}/size/{pageSize}")]
    public async Task<IActionResult> GetByTenant(int tenantId, int filialId, int page, int pageSize, [FromQuery] int? statusId = null)
    {
        var list = await _repo.GetByTenantAsync(tenantId, filialId, page, pageSize, statusId);
        return Ok(list);
    }

    [HttpPut("tenant/{tenantId}/id/{id}/filial/{filialId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, int filialId, [FromBody] EstoquesFiliais estoquesFiliais)
    {
        if (estoquesFiliais == null || id != estoquesFiliais.Id || tenantId != estoquesFiliais.TenantId || filialId != estoquesFiliais.FilialId)
            return BadRequest(ApiResponse.Fail("Id/TenantId/FilialId inválido ou payload inválido."));

        var exists = await _repo.GetByIdAsync(tenantId, id);
        if (exists == null) return NotFound(ApiResponse.Ok("Estoque da filial não encontrado."));
        if (exists.IsActive && !estoquesFiliais.IsActive)//insumo ativo no banco e estou tentando inativar
            if (verificarInumos(tenantId, id))//verificar se esta associado a alguma ordem de compra, se sim, não posso inativar
                return BadRequest(ApiResponse.Fail("Não é possível inativar, este insumo está associado a ordens de compras ativas."));

        estoquesFiliais.UpdatedAt = DateTime.Now;
        estoquesFiliais.CustoTotal = estoquesFiliais.CustoMedio * estoquesFiliais.QuantidadeAtual;

        await _repo.UpdateAsync(estoquesFiliais);
        return Ok(ApiResponse.Ok("Estoques editado com sucesso."));
    }

    private bool verificarInumos(int TenantId, int UniMedId)
    {
        //var sql = @"
        //SELECT 1
        //FROM insumos 
        //WHERE insumos.tenantid = @TenantId 
        //  AND insumos.unidademedidaid = @UniMedId
        //  AND insumos.deleted = false
        //LIMIT 1";

        //var res = Helper.DLookup<int>(sql, new { TenantId, UniMedId });
        //if (res.Any())
        //    return true;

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
            return BadRequest(ApiResponse.Fail("Não é possível remover, este Insumo está associado a ordens de compras."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.RemoveAsync(existing);
        return Ok(ApiResponse.Ok("Insumo removido com sucesso."));
    }
}
