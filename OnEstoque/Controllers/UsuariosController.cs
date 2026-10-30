using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Service;
using OnEstoque.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige autenticação (JWT via cookie) para todos os endpoints deste controller
public class UsuariosController : ControllerBase
{
    private readonly IUsuariosRepository _repo;
    private readonly IPerfisRepository _repoPerfis;
    private readonly IPermissoesRepository _repoPermissoes;
    private readonly IRegistersRepository _repoRegisters;
    private readonly ConfigToken _configToken;
    private readonly TokenService _tokenService;

    public UsuariosController(IUsuariosRepository repo, IPerfisRepository repoPerfis, 
        IPermissoesRepository repoPermissoes, ConfigToken configToken, TokenService tokenService, IRegistersRepository repoRegisters)
    {
        _repo = repo;
        _repoPerfis = repoPerfis;
        _repoPermissoes = repoPermissoes;
        _configToken = configToken;
        _tokenService = tokenService;
        _repoRegisters = repoRegisters;
    }

    [HttpPost("tenant/{TenantId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(int TenantId, [FromBody] Usuarios usuario)
    {
        if (usuario == null) return BadRequest(ApiResponse.Fail("Payload inválido."));

        if (usuario.TenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId é obrigatório."));

        if (usuario.TenantId != TenantId) return BadRequest(ApiResponse.Fail("TenantId no payload não corresponde ao TenantId na URL."));

        if (string.IsNullOrWhiteSpace(usuario.Nome)) return BadRequest(ApiResponse.Fail("Nome é obrigatório."));

        if (string.IsNullOrWhiteSpace(usuario.Login)) return BadRequest(ApiResponse.Fail("Login é obrigatório."));

        if (string.IsNullOrWhiteSpace(usuario.Senha)) return BadRequest(ApiResponse.Fail("Senha é obrigatória no campo Senha (texto plano será convertido)."));
        
        if (await _repo.ExistsByLoginAsync(usuario.TenantId, usuario.Login))
            return Conflict(ApiResponse.Fail("Já existe um usuário com esse login para a empresa."));

        if (await _repo.ExistsByNameAsync(usuario.TenantId, usuario.Nome))
            return Conflict(ApiResponse.Fail("Já existe um usuário com esse nome para a empresa."));

        // Hash da senha: aqui assumimos que cliente enviou senha em SenhaHash (texto plano)
        var plain = usuario.Senha.Trim();
        usuario.Senha = BCrypt.Net.BCrypt.HashPassword(plain);

        await _repo.AddAsync(usuario);

        // não retornar SenhaHash
        usuario.Login = null!;
        usuario.Senha = null!;

        return Ok(ApiResponse.Ok("Usuário criado com sucesso."));
    }

    [HttpGet("tenant/{TenantId}")]
    public async Task<IActionResult> GetAllUsuarios(int TenantId)
    {
        var u = await _repo.GetAllUsuarios(TenantId);
        if (u == null) return NotFound(ApiResponse.Fail("Nenhum usuário encontrado."));
        foreach (var usuario in u) usuario.Senha = null!;
        return Ok(u);
    }


    [HttpGet("tenant/{TenantId}/id/{id}")]
    public async Task<IActionResult> Get(int TenantId, int id)
    {
        var u = await _repo.GetByIdAsync(TenantId,id);
        if (u == null) return NotFound();
        u.Senha = null!;
        return Ok(u);
    }

    
    [HttpGet("search/tenant/{TenantId}")]
    public async Task<IActionResult> Search(int TenantId, [FromQuery] string q)
    {
        if (TenantId <= 0) return BadRequest(ApiResponse.Fail("TenantId inválido."));
        var list = await _repo.SearchByNameAsync(TenantId, q ?? string.Empty);
        foreach (var u in list) u.Senha = null!;
        return Ok(list);
    }

    [HttpPut("tenant/{tenantId}/id/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int tenantId, int id, [FromBody] Usuarios usuario)
    {
        if (usuario == null || tenantId <= 0 || id <= 0)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));
        if (id != usuario.Id || tenantId != usuario.TenantId)
            return BadRequest(ApiResponse.Fail("Id/TenantId inválido ou payload inválido."));

        var exists = await _repo.GetByIdAsync(usuario.TenantId, usuario.Id);
        if (exists == null)
            return BadRequest(ApiResponse.Fail("Usuário não encontrado."));

        if (usuario.Login.ToLower() == "master" && !usuario.IsActive) return NotFound(ApiResponse.Fail("Não é possível inativar o usuário Master."));

        if (!string.IsNullOrWhiteSpace(usuario.Senha))
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha.Trim());

        if (string.IsNullOrEmpty(usuario.Senha))
            usuario.Senha = exists.Senha;

        if(!exists.IsActive && usuario.IsActive)
            if(verificarPerfil(tenantId, usuario.PerfilId))
                return BadRequest(ApiResponse.Fail("Não é possível ativar este usuário enquanto o perfil associado a ele estiver inativo."));

        await _repo.UpdateAsync(usuario);

        return Ok(ApiResponse.Ok("Usuário atualizado com sucesso."));
    }

    private bool verificarPerfil(int TenantId, int PerfilId)
    {
        var sql = @"
        SELECT 1
        FROM perfis 
        WHERE perfis.tenantid = @TenantId 
          AND perfis.id = @PerfilId
          AND perfis.isactive = true
        LIMIT 1";

        var res = Helper.DLookup<int>(sql, new { TenantId, PerfilId });
        if (res.Any())
            return false;

        return true;
    }

    [HttpDelete("tenant/{TenantId}/id/{id}/user/{userid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int TenantId, int id, int userid)
    {
        var existing = await _repo.GetByIdAsync(TenantId, id);
        if (existing == null) return NotFound(ApiResponse.Fail("Usuario não encontrado."));

        if(existing.Login.ToLower() == "master") return NotFound(ApiResponse.Fail("Não é possível remover o usuário Master."));

        //existing.Deleted = true;
        //existing.DeletedAt = DateTime.Now;
        //existing.DeletedBy = userid;

        existing.IsActive = false;
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = userid;

        await _repo.RemoveAsync(existing);

        if (existing.Nome.Contains("*excluir*"))
        {
            return Ok(ApiResponse.Ok("Usuário removido com sucesso"));
        }

        return Ok(ApiResponse.Ok("Usuário inativado com sucesso, usuários podem somente ser inativados."));
    }

    [HttpPost("authenticate")]
    [AllowAnonymous]
    public async Task<IActionResult> Authenticate([FromBody] LoginDTO loginModel)
    {
        if (loginModel == null)
            return BadRequest("Payload inválido.");

        if (loginModel.TenantId <= 0)
            return BadRequest("TenantId é obrigatório.");

        if (string.IsNullOrWhiteSpace(loginModel.Login) || string.IsNullOrWhiteSpace(loginModel.Senha))
            return BadRequest("Login e Senha (senha em texto plano) são obrigatórios.");

        var register = await _repoRegisters.GetByIdAsync(loginModel.TenantId);

        if (register == null)
            return Unauthorized(new { message = "Registo de empresa não encontrado." });

        if (!register.IsAccepted)
            return Unauthorized(new { message = "Seu registo de acesso está em processo de autorização de uso." });


        var user = await _repo.GetByLoginAsync(loginModel.TenantId, loginModel.Login);

        if (user == null)
            return Unauthorized(new { message = "Usuário não encontrado." });

        if(!user.IsActive || user.Deleted)
            return Unauthorized(new { message = "Usuário não encontrado." });

        var verify = BCrypt.Net.BCrypt.Verify(loginModel.Senha, user.Senha);
        if (!verify)
            return Unauthorized(new { message = "Usuário não encontrado." });

        var perfil = await _repoPerfis.GetByIdAsync(user.TenantId, user.PerfilId);
        if (perfil == null)
            return StatusCode(500, new { message = "Perfil do usuário não encontrado." });

        var permissoes = await _repoPermissoes.GetByPerfilAsync(user.TenantId, user.PerfilId);
        if (permissoes == null)
            return StatusCode(500, new { message = "Permissões do perfil não encontradas." });

        var tokenResponse = _tokenService.GerarToken(user, perfil, permissoes.ToList());

        if (!tokenResponse.IsOk)
            return StatusCode(500, new { message = "Erro ao gerar token", error = tokenResponse.Error });

        user.Senha = null!;

        var token = tokenResponse.Data?.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(token))
            return StatusCode(500, new { message = "Token gerado está vazio." });

        // Token original intacto no cookie
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Secure = true,
            Expires = DateTime.UtcNow.AddHours(8)
        });

        // Cópia sem assinatura para retorno no body
        var jwtSemAssinatura = GetTokenWithEmptySignature(token);

        return Ok(new { Usuario = user, jwt = jwtSemAssinatura });
    }

    [HttpGet("chupabatata")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    private static string GetTokenWithEmptySignature(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return string.Empty;

        var parts = token.Split('.');
        if (parts.Length != 3)
            return token;

        // Header.Payload. (assinatura vazia)
        return $"{parts[0]}.{parts[1]}.{"?<|/7F<oRuu9}5o(|]1MgE([-tG3@h/IBDVjjWTy~$UgX}9T0/v_>k|KrN*}}Tbr"}";
    }
}
