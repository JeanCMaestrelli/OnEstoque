using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Repositories;
using OnEstoque.Services;
namespace OnEstoque.Controllers;

[ApiController, Authorize, Route("api/[controller]/tenant/{tenantId:int}")]
public sealed class SecoesController(SecoesRepository repo, IOrdensExpedienteRepository expediente) : ControllerBase
{
    private ExpedienteAcesso Acesso => ExpedienteAcesso.FromClaims(User);
    [HttpGet("opcoes")]
    public Task<IActionResult> Opcoes(int tenantId) => OrdensExpedienteController.Tratar(this, async () => Ok(await expediente.Opcoes(Acesso)));
    [HttpGet("filial/{filialId:int}")]
    public Task<IActionResult> Lista(int tenantId, int filialId) => OrdensExpedienteController.Tratar(this, async () => Ok(new { Itens = await repo.Lista(Acesso, filialId), Saldos = await repo.Saldos(Acesso, filialId) }));
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Criar(int tenantId, SecaoSalvarRequest r) => OrdensExpedienteController.Tratar(this, async () => Ok(ApiResponse.Ok("Seção criada.", await repo.Salvar(Acesso, null, r))));
    [HttpPut("{id:int}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Editar(int tenantId, int id, SecaoSalvarRequest r) => OrdensExpedienteController.Tratar(this, async () => Ok(ApiResponse.Ok("Seção atualizada.", await repo.Salvar(Acesso, id, r))));
    [HttpDelete("{id:int}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Excluir(int tenantId, int id) => OrdensExpedienteController.Tratar(this, async () => Ok(ApiResponse.Ok("Seção excluída.", await repo.Salvar(Acesso, id, new(), true))));
}
