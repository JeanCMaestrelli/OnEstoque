using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;

namespace OnEstoque.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MovimentosEstoqueController : ControllerBase
    {
        private readonly IMovimentosEstoqueRepository _repo;
        public MovimentosEstoqueController(IMovimentosEstoqueRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("tenant/{tenantId}/filial/{filialId}/movimentos/page/{page}/size/{pageSize}")]
        public async Task<IActionResult> GetMovimentosAsync(int tenantId, int filialId, int page, int pageSize, [FromQuery] int? statusId = null, [FromQuery] int? codigo = null)
        {
            var p = await _repo.GetMovimentosAsync(tenantId, filialId, page, pageSize, statusId, codigo);
            return p == null ? NotFound(ApiResponse.Fail("Tipos de Movimentos não encontrados.")) : Ok(p);
        }

        [HttpGet("tenant/{tenantId}/itens/{movimentosEstoqueId}")]
        public async Task<IActionResult> GetItensMovimentosAsync(int tenantId, int movimentosEstoqueId)
        {
            var p = await _repo.GetItensMovimentosAsync(tenantId,movimentosEstoqueId);
            return p == null ? NotFound(ApiResponse.Fail("Itens do movimento não encontrados.")) : Ok(p);
        }

        [HttpPost("tenant/{tenantId}/usuario/{usuarioId}/filial/{filialId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(int tenantId, int filialId,int usuarioId,[FromBody] MovimentosEstoqueDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.IdOE != 0)
                return BadRequest(ApiResponse.Fail("Movimentos de OE devem ser registrados no expediente."));

            if (dto.IdOC != 0)
                return BadRequest(ApiResponse.Fail("Entradas de ordem de compra devem ser registradas pela conferência da ordem."));

            dto.CreatedBy = usuarioId;
            dto.UpdatedBy = usuarioId;

            await _repo.AddAsync(dto);

            return Ok(ApiResponse.Ok("Movimento cadastrado com sucesso."));
        }


        [HttpPut("tenant/{tenantId}/usuario/{usuarioId}/id/{id}/aprovado/{aprovado}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Put(int tenantId, int usuarioId, int id, int aprovado, [FromBody] MovimentoAprovacaoRequest? request)
        {
            if(aprovado != 0 && aprovado != 1 && aprovado != 2)
                return BadRequest(ApiResponse.Fail("Valor de aprovação inválido."));
            if ((aprovado == 0 || aprovado == 2) && string.IsNullOrWhiteSpace(request?.Motivo))
                return BadRequest(ApiResponse.Fail("Informe o motivo para rejeitar ou cancelar o movimento."));
            else
            {
                switch (aprovado)
                {
                    case 0:
                        // Rejeitado
                        aprovado = 3;
                        break;
                    case 1:
                        // Aprovado
                        aprovado = 2;
                        break;
                    case 2:
                        // Cancelado
                        aprovado = 5;
                        break;
                }
            }
               
            var p = await _repo.AprovarMovimentoAsync(tenantId, usuarioId,id,aprovado, request?.Motivo?.Trim());

            if(p.IsOk)
                return Ok(ApiResponse.Ok(p.data));
            else
                return BadRequest(ApiResponse.Fail(p.Error));
        }

        // DELETE api/<MovimentosEstoqueController>/5
        //[HttpDelete("tenant/{tenantId}/usuario/{usuarioId}/id/{id}")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int tenantId, int usuarioId, int id)
        //{

        //}


        [HttpGet("tenant/{tenantId}/filial/{filialId}/insumoslookup")]
        public async Task<IActionResult> GetInsumosLookupAsync(int tenantId, int filialId)
        {
            var p = await _repo.GetInsumosLookupAsync(tenantId, filialId);
            return p == null ? NotFound(ApiResponse.Fail("Insumos não encontrados.")) : Ok(p);
        }

        [HttpGet("tenant/{tenantId}/filial/{filialId}/movimentostipos")]
        public async Task<IActionResult> GetMovimentosTiposAsync(int tenantId, int filialId)
        {
            var p = await _repo.GetMovimentosTiposAsync();
            return p == null ? NotFound(ApiResponse.Fail("Tipos de Movimentos não encontrados.")) : Ok(p);
        }
    }
}
