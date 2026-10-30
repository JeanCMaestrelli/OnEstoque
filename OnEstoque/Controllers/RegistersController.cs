using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using System;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class RegistersController : ControllerBase
{
    private readonly IRegistersRepository _repo;
    private readonly ILogger<RegistersController> _logger;

    public RegistersController(IRegistersRepository repo, ILogger<RegistersController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpPost]
    [AllowAnonymous] // Cadastro de novo tenant/empresa precisa ser público (não há usuário autenticado ainda)
    [ValidateAntiForgeryToken]
    //########## LOGIN E SENHA SÃO OBRIGATÓRIOS PARA CADASTRO DE NOVO TENANT/EMPRESA ##########
    public async Task<IActionResult> Post([FromBody] Registers register)
    {
        if (register == null)
            return BadRequest(ApiResponse.Fail("Payload inválido."));

        if (string.IsNullOrWhiteSpace(register.Login))
            return BadRequest(ApiResponse.Fail("Login é obrigatório."));

        if (string.IsNullOrWhiteSpace(register.Senha))
            return BadRequest(ApiResponse.Fail("Senha é obrigatória."));

        if (string.IsNullOrWhiteSpace(register.Cnpj))
            return BadRequest(ApiResponse.Fail("Cnpj é obrigatório."));

        var existing = await _repo.GetByCnpjAsync(register.Cnpj);
        if (existing != null)
            return BadRequest(ApiResponse.Fail("Cnpj já cadastrado."));

        // Hash da senha
        register.Senha = BCrypt.Net.BCrypt.HashPassword(register.Senha);
        await _repo.AddAsync(register);

        // Não retornar a senha (mesmo já hasheada) na resposta
        register.Senha = null;

        return Ok(ApiResponse.Ok("Cadastro realizado com sucesso."));
        
    }

    [HttpGet("tenant/{tenantid}")]
    public async Task<IActionResult> Get(int tenantid)
    {
        if (tenantid <= 0)
            return BadRequest(ApiResponse.Fail("Id inválido."));

        var r = await _repo.GetByIdAsync(tenantid);
        if (r == null)
            return NotFound(ApiResponse.Fail("Cadastro não encontrado."));
        r.Senha = null;
        return Ok(r);
    }

    [HttpGet()]
    public async Task<IActionResult> GetAll()
    {
        // Keep the legacy array response while limiting it to the authenticated tenant.
        if (!int.TryParse(User.FindFirst("TenantId")?.Value, out var tenantId) || tenantId <= 0)
            return Unauthorized(ApiResponse.Fail("Tenant do usuário autenticado inválido."));
        var register = await _repo.GetByIdAsync(tenantId);
        if (register == null) return Ok(Array.Empty<Registers>());
        register.Senha = null;
        return Ok(new[] { register });
    }

    [HttpPut("tenant/{tenantid}/usuario/{usuarioid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantid, int usuarioid, [FromBody] Registers register)
    {
        if (register == null || tenantid != register.TenantId)
            return BadRequest(ApiResponse.Fail("Id inválido ou payload inválido."));

        var existing = await _repo.GetByIdAsync(tenantid);
        if (existing == null)
            return NotFound(ApiResponse.Fail("Cadastro não encontrado."));

        if (existing.TenantId != register.TenantId)
            return BadRequest(ApiResponse.Fail("TenantId inválido ou payload inválido."));

        await _repo.UpdateAsync(register);
        return NoContent();
    }

    [HttpDelete("tenant/{tenantid}/usuario/{usuarioid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int tenantid,int usuarioid)
    {
        if (tenantid <= 0)
            return BadRequest(ApiResponse.Fail("Id inválido."));

        var existing = await _repo.GetByIdAsync(tenantid);
        if (existing == null)
            return NotFound(ApiResponse.Fail("Cadastro não encontrado."));

        if(existing.TenantId != tenantid)
            return BadRequest(ApiResponse.Fail("TenantId inválido."));

        existing.IsAccepted = false;
        existing.Deleted = true;
        existing.DeletedAt = DateTime.Now;
        existing.DeletedBy = usuarioid;

        await _repo.RemoveAsync(existing);
        return Ok(ApiResponse.Ok("Cadastro removido com sucesso."));
       
    }
}