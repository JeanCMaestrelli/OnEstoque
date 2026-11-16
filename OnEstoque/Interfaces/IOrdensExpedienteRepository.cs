using OnEstoque.Dto;
using OnEstoque.Services;
namespace OnEstoque.Interfaces;

public interface IOrdensExpedienteRepository
{
    Task<object> Opcoes(ExpedienteAcesso a);
    Task<object> Contexto(ExpedienteAcesso a, int filialId);
    Task<object> Lista(ExpedienteAcesso a, int filialId, int page, int pageSize, int? statusId);
    Task<object> Detalhe(ExpedienteAcesso a, int id);
    Task<int> Criar(ExpedienteAcesso a, ExpedienteRequest request);
    Task Executar(ExpedienteAcesso a, int id, string acao, ExpedienteRequest request);
}
