using System.Security.Claims;

namespace OnEstoque.Services;

public sealed record OrdemCompraAcesso(int TenantId, int UsuarioId, int FilialId, bool VerFiliais)
{
    public static OrdemCompraAcesso FromClaims(ClaimsPrincipal user) => new(
        int.Parse(user.FindFirstValue("TenantId")!), int.Parse(user.FindFirstValue("UserId")!),
        int.TryParse(user.FindFirstValue("FilialId"), out var filial) ? filial : 0,
        bool.TryParse(user.FindFirstValue("VerFiliais"), out var allowed) && allowed);

    public bool PermiteFilial(int filialId) => filialId > 0 && (VerFiliais || filialId == FilialId);
}

public sealed class OrdemCompraException : Exception
{
    public int StatusCode { get; }
    public OrdemCompraException(string message, int statusCode = 400) : base(message) => StatusCode = statusCode;
}
