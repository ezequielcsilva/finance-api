using System.Security.Claims;
using Finance.Common.Application.Exceptions;

namespace Finance.Common.Infrastructure.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirst(CustomClaims.Sub)?.Value ??
                         principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userId, out Guid parsedUserId) ?
            parsedUserId :
            throw new FinanceException("User.NotFound", "User identifier is unavailable");
    }

    public static Guid? GetTenantId(this ClaimsPrincipal? principal)
    {
        string? tenantId = principal?.FindFirst(CustomClaims.TenantId)?.Value;

        return Guid.TryParse(tenantId, out Guid parsedTenantId) ? parsedTenantId : null;
    }

    public static bool HasRole(this ClaimsPrincipal? principal, string role)
    {
        return principal?.IsInRole(role) ?? false;
    }
}
