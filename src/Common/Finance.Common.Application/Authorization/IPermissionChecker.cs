using System.Security.Claims;

namespace Finance.Common.Application.Authorization;

/// <summary>
/// Verifica se o usuário possui uma permissão específica com base em suas roles.
/// </summary>
public interface IPermissionChecker
{
    bool HasPermission(ClaimsPrincipal user, string permission);
}
