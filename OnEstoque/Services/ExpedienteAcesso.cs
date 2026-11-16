using System.Security.Claims;
namespace OnEstoque.Services;

public sealed record ExpedienteAcesso(int TenantId, int UsuarioId, int FilialId, bool VerFiliais, bool Aprovar)
{
    public static ExpedienteAcesso FromClaims(ClaimsPrincipal user)
    {
        var a = OrdemCompraAcesso.FromClaims(user);
        return new(a.TenantId, a.UsuarioId, a.FilialId, a.VerFiliais,
            bool.TryParse(user.FindFirstValue("AprovaOE"), out var allowed) && allowed);
    }
    public bool PermiteFilial(int filial) => filial > 0 && (VerFiliais || filial == FilialId);
}
public sealed class ExpedienteException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
