using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;

namespace OnEstoque.Services;

/// <summary>Enforces signed tenant, branch and screen-action claims for API actions.</summary>
public sealed class ApiAuthorizationFilter : IAsyncActionFilter
{
    private static readonly IReadOnlyDictionary<string, string> Screens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Registers"] = "CAD_EMPRESA", ["Filiais"] = "CAD_FILIAL", ["Fornecedores"] = "CAD_FORNECEDOR",
        ["Insumos"] = "CAD_INSUMOS", ["EstoquesFiliais"] = "CAD_ESTOQUE", ["MovimentosEstoque"] = "CAD_MOVIMENTOS_ESTOQUE",
        ["InsumosFornecedores"] = "CAD_INSUMOS_FORNECEDOR", ["Perfis"] = "CAD_PERMISSOES", ["Permissoes"] = "CAD_PERMISSOES",
        ["UnidadesMedidas"] = "CAD_UNIDADE_MEDIDA", ["Usuarios"] = "CAD_USUARIOS", ["OrdensCompra"] = "CAD_OC", ["Painel"] = "HOME", ["Secoes"] = "CAD_SECOES", ["OrdensExpediente"] = "CAD_OE"
    };

    private readonly AppDbContext _db;
    public ApiAuthorizationFilter(AppDbContext db) => _db = db;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any()) { await next(); return; }

        var principal = context.HttpContext.User;
        if (principal.Identity?.IsAuthenticated != true) { context.Result = new UnauthorizedResult(); return; }
        if (!int.TryParse(principal.FindFirstValue("UserId"), out var userId) || userId <= 0 ||
            !int.TryParse(principal.FindFirstValue("TenantId"), out var tenantId) || tenantId <= 0)
        { context.Result = new UnauthorizedObjectResult(new { message = "Claims de usuário inválidas." }); return; }

        var controller = context.RouteData.Values["controller"]?.ToString() ?? string.Empty;
        if (!Screens.TryGetValue(controller, out var screen)) { context.Result = new ForbidResult(); return; }
        var verb = context.HttpContext.Request.Method;
        var action = verb.ToUpperInvariant() switch { "GET" => "Ler", "POST" => "Salvar", "PUT" or "PATCH" => "Editar", "DELETE" => "Excluir", _ => null };
        var isMovementCreate = controller.Equals("MovimentosEstoque", StringComparison.OrdinalIgnoreCase) &&
            verb.Equals("POST", StringComparison.OrdinalIgnoreCase);
        var hasActionPermission = action is not null && HasPermission(principal, screen, action);
        if (controller.Equals("OrdensCompra", StringComparison.OrdinalIgnoreCase))
        {
            var podeOperarOC = bool.TryParse(principal.FindFirstValue("AprovaOC"), out var aprovaOC) && aprovaOC;
            hasActionPermission = podeOperarOC || verb.Equals("GET", StringComparison.OrdinalIgnoreCase) && HasPermission(principal, screen, "Ler");
        }
        if (controller.Equals("OrdensExpediente", StringComparison.OrdinalIgnoreCase))
        {
            var aprova = bool.TryParse(principal.FindFirstValue("AprovaOE"), out var pode) && pode;
            hasActionPermission = aprova || HasPermission(principal, "CAD_OE", "Ler");
        }
        if (isMovementCreate)
            hasActionPermission = HasPermission(principal, screen, "Salvar") || HasPermission(principal, screen, "Editar");
        if (!hasActionPermission) { context.Result = new ForbidResult(); return; }

        if (controller.Equals("MovimentosEstoque", StringComparison.OrdinalIgnoreCase) && verb.Equals("PUT", StringComparison.OrdinalIgnoreCase) &&
            context.ActionArguments.ContainsKey("aprovado") &&
            (!HasPermission(principal, screen, "Salvar") && !HasPermission(principal, screen, "Editar") ||
             !bool.TryParse(principal.FindFirstValue("AprovaES"), out var canApprove) || !canApprove))
        { context.Result = new ForbidResult(); return; }

        foreach (var route in context.RouteData.Values.Where(x => x.Key.Equals("tenantId", StringComparison.OrdinalIgnoreCase)))
            if (!Matches(route.Value, tenantId)) { context.Result = new ForbidResult(); return; }
        foreach (var argument in context.ActionArguments)
        {
            if (argument.Key.Equals("tenantId", StringComparison.OrdinalIgnoreCase) && !Matches(argument.Value, tenantId))
            { context.Result = new ForbidResult(); return; }
            if (argument.Value is not null && !ValidateTenant(argument.Value, tenantId))
            { context.Result = new ForbidResult(); return; }
        }

        // Legacy URL actor parameters are overwritten by the authenticated user's ID.
        foreach (var key in context.ActionArguments.Keys.Where(k => k.Equals("usuarioId", StringComparison.OrdinalIgnoreCase) || k.Equals("userid", StringComparison.OrdinalIgnoreCase)).ToArray())
            context.ActionArguments[key] = userId;

        var verFiliais = bool.TryParse(principal.FindFirstValue("VerFiliais"), out var allBranches) && allBranches;
        int? ownBranch = int.TryParse(principal.FindFirstValue("FilialId"), out var parsedBranch) ? parsedBranch : null;
        var branchIds = GetBranchIds(context);
        if (controller.Equals("Filiais", StringComparison.OrdinalIgnoreCase) && context.ActionArguments.TryGetValue("id", out var branchArg) &&
            int.TryParse(Convert.ToString(branchArg, CultureInfo.InvariantCulture), out var branchRouteId) && branchRouteId > 0)
            branchIds.Add(branchRouteId);

        if (branchIds.Count > 0)
        {
            branchIds = branchIds.Distinct().ToList();
            if (branchIds.Any(x => x <= 0) || (!verFiliais && (ownBranch is null || branchIds.Any(x => x != ownBranch))))
            { context.Result = new ForbidResult(); return; }
            var validIds = await _db.Filiais.AsNoTracking().Where(f => f.TenantId == tenantId && branchIds.Contains(f.Id))
                .Select(f => f.Id).ToListAsync(context.HttpContext.RequestAborted);
            if (validIds.Count != branchIds.Count) { context.Result = new ForbidResult(); return; }
        }

        // Resource IDs can expose branch data even when the route omits FilialId.
        context.ActionArguments.TryGetValue("id", out var resourceIdValue);
        if (resourceIdValue is null && controller.Equals("MovimentosEstoque", StringComparison.OrdinalIgnoreCase))
            context.ActionArguments.TryGetValue("movimentosEstoqueId", out resourceIdValue);
        if (!verFiliais && resourceIdValue is not null &&
            int.TryParse(Convert.ToString(resourceIdValue, CultureInfo.InvariantCulture), out var resourceId) && resourceId > 0)
        {
            if (ownBranch is null) { context.Result = new ForbidResult(); return; }
            if (controller.Equals("EstoquesFiliais", StringComparison.OrdinalIgnoreCase))
            {
                var resourceBranch = await _db.EstoquesFiliais.AsNoTracking().Where(x => x.TenantId == tenantId && x.Id == resourceId)
                    .Select(x => (int?)x.FilialId).FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                if (resourceBranch != ownBranch) { context.Result = new ForbidResult(); return; }
            }
            else if (controller.Equals("MovimentosEstoque", StringComparison.OrdinalIgnoreCase))
            {
                var movementBranches = await _db.MovimentosEstoque.AsNoTracking().Where(x => x.TenantId == tenantId && x.Id == resourceId)
                    .Select(x => new { x.FilialId, x.FilialTransfId }).FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                if (movementBranches is null || movementBranches.FilialId != ownBranch && movementBranches.FilialTransfId != ownBranch)
                { context.Result = new ForbidResult(); return; }
            }
            else if (controller.Equals("Usuarios", StringComparison.OrdinalIgnoreCase))
            {
                var targetBranch = await _db.Usuarios.AsNoTracking().Where(x => x.TenantId == tenantId && x.Id == resourceId)
                    .Select(x => x.FilialId).FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                if (targetBranch != ownBranch) { context.Result = new ForbidResult(); return; }
            }
        }

        // This endpoint has no filial parameter, so it cannot safely return a branch-scoped summary.
        if (!verFiliais && controller.Equals("EstoquesFiliais", StringComparison.OrdinalIgnoreCase) &&
            context.ActionDescriptor.RouteValues.TryGetValue("action", out var actionName) && actionName.Equals("GetStatusEstoque", StringComparison.OrdinalIgnoreCase))
        { context.Result = new ForbidResult(); return; }

        StampActor(context, userId, verb);
        var executed = await next();
        ScopeBranchLists(executed, controller, ownBranch, verFiliais);
    }

    private static bool HasPermission(ClaimsPrincipal user, string screen, string action) =>
        bool.TryParse(user.FindFirstValue($"{screen}_{action}"), out var allowed) && allowed;

    private static bool Matches(object? value, int id) => value is not null &&
        int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var actual) && actual == id;

    private static bool ValidateTenant(object value, int tenantId)
    {
        var property = value.GetType().GetProperty("TenantId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        return property is null || Matches(property.GetValue(value), tenantId);
    }

    private static bool IsBranchKey(string key) => key.Equals("filialId", StringComparison.OrdinalIgnoreCase) ||
        key.Equals("filialTransferenciaId", StringComparison.OrdinalIgnoreCase) || key.Equals("filialTransfId", StringComparison.OrdinalIgnoreCase);

    private static List<int> GetBranchIds(ActionExecutingContext context)
    {
        var result = new List<int>();
        foreach (var item in context.RouteData.Values)
            if (IsBranchKey(item.Key) && int.TryParse(Convert.ToString(item.Value, CultureInfo.InvariantCulture), out var id)) result.Add(id);
        foreach (var item in context.ActionArguments)
        {
            if (IsBranchKey(item.Key) && int.TryParse(Convert.ToString(item.Value, CultureInfo.InvariantCulture), out var id)) result.Add(id);
            if (item.Value is null) continue;
            foreach (var property in item.Value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => IsBranchKey(p.Name)))
                if (property.GetValue(item.Value) is { } value && int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out id)) result.Add(id);
        }
        return result;
    }

    private static void StampActor(ActionExecutingContext context, int userId, string verb)
    {
        foreach (var value in context.ActionArguments.Values.Where(x => x is not null))
        {
            var auditFields = verb.Equals("POST", StringComparison.OrdinalIgnoreCase) ? new[] { "CreatedBy", "UpdatedBy" } :
                verb.Equals("DELETE", StringComparison.OrdinalIgnoreCase) ? new[] { "DeletedBy", "UpdatedBy" } : new[] { "UpdatedBy" };
            foreach (var name in auditFields)
            {
                var property = value!.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property?.CanWrite == true && (Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType) == typeof(int))
                    property.SetValue(value, userId);
            }
        }
    }

    private static void ScopeBranchLists(ActionExecutedContext executed, string controller, int? ownBranch, bool canViewOtherBranches)
    {
        if (canViewOtherBranches || executed.Result is not ObjectResult result) return;
        if (controller.Equals("Filiais", StringComparison.OrdinalIgnoreCase) && result.Value is IEnumerable<OnEstoque.Models.Filiais> branches)
            executed.Result = new ObjectResult(ownBranch is null ? new List<OnEstoque.Models.Filiais>() : branches.Where(x => x.Id == ownBranch).ToList()) { StatusCode = result.StatusCode };
        else if (controller.Equals("Usuarios", StringComparison.OrdinalIgnoreCase) && result.Value is IEnumerable<OnEstoque.Models.Usuarios> users)
            executed.Result = new ObjectResult(ownBranch is null ? new List<OnEstoque.Models.Usuarios>() : users.Where(x => x.FilialId == ownBranch).ToList()) { StatusCode = result.StatusCode };
    }
}
