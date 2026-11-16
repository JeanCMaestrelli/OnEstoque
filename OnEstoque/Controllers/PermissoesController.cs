using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class PermissoesController : ControllerBase
{
    private readonly IPermissoesRepository _repo;
    public PermissoesController(IPermissoesRepository repo) => _repo = repo;

    [HttpPost("tenant/{tenantId}/CodTela/{CodTela}/telaId/{telaId}/perfil/{perfilId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int tenantId, string? CodTela, int telaId, int perfilId, [FromBody] Permissoes permissao)
    {
        if (permissao == null) return BadRequest("Payload inválido.");
        if (permissao.IdPerfil <= 0 || string.IsNullOrWhiteSpace(permissao.CodTela))
            return BadRequest("PerfilId e CodTela são obrigatórios.");
        if (CodTela != permissao.CodTela || tenantId != permissao.TenantId || telaId != permissao.TelaId || perfilId != permissao.IdPerfil)
            return BadRequest("Id/TenantId inválido ou payload inválido.");

        if (!await _repo.ReferenciasValidasAsync(tenantId, perfilId, telaId, CodTela!))
            return BadRequest(ApiResponse.Fail("O perfil ou a tela não corresponde a um cadastro válido deste tenant."));

        permissao.Id = 0;
        permissao.Deleted = false;
        permissao.DeletedAt = null;
        permissao.DeletedBy = null;
        permissao.CreatedAt = DateTime.Now;
        permissao.UpdatedAt = DateTime.Now;

        await _repo.AddAsync(permissao);
        return Ok(ApiResponse.Ok("Permissões alteradas com sucesso."));
    }

    [HttpGet("tenant/{tenantId}/id/{id}")]
    public async Task<IActionResult> Get(int tenantId, int id)
    {
        var p = await _repo.GetByIdAsync(tenantId, id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpGet("tenant/{tenantId}/perfil/{perfilId}")]
    public async Task<IActionResult> GetByPerfil(int tenantId, int perfilId)
    {
        var list = await _repo.GetByPerfilAsync(tenantId, perfilId);
        return Ok(list);
    }

    [HttpPut("tenant/{tenantId}/id/{id}/CodTela/{CodTela}/telaId/{telaId}/perfil/{perfilId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, string? CodTela, int telaId, int perfilId, [FromBody] Permissoes permissao)
    {
        if (permissao == null || id != permissao.Id || tenantId != permissao.TenantId || 
            CodTela != permissao.CodTela || telaId != permissao.TelaId || perfilId != permissao.IdPerfil)
            return BadRequest("Id/TenantId inválido ou payload inválido.");

        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound();
        if (existing.IdPerfil != perfilId || existing.TelaId != telaId || existing.CodTela != CodTela ||
            !await _repo.ReferenciasValidasAsync(tenantId, perfilId, telaId, CodTela!))
            return BadRequest(ApiResponse.Fail("O registro não corresponde ao perfil e à tela informados."));

        // Preserva a criação e altera somente as permissões editáveis.
        // Datas UTC do navegador não devem sobrescrever timestamp sem fuso.
        existing.Ler = permissao.Ler;
        existing.Salvar = permissao.Salvar;
        existing.Editar = permissao.Editar;
        existing.Excluir = permissao.Excluir;
        existing.IsActive = permissao.IsActive;
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = permissao.UpdatedBy;
        await _repo.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("tenant/{tenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantId, int id, int userid)
    {
        var existing = await _repo.GetByIdAsync(tenantId, id);
        if (existing == null) return NotFound(ApiResponse.Fail("Permissão não encontrada para exclusão."));

        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = userid;

        await _repo.RemoveAsync(existing);
        return Ok(ApiResponse.Ok("Permissão removida com sucesso..."));
    }
}

