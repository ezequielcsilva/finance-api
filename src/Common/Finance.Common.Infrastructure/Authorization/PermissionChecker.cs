using System.Security.Claims;
using Finance.Common.Application.Authorization;
using Finance.Common.Presentation.Authorization;

namespace Finance.Common.Infrastructure.Authorization;

internal sealed class PermissionChecker : IPermissionChecker
{
    public bool HasPermission(ClaimsPrincipal user, string permission)
    {
        if (user.IsInRole(AuthorizationPolicies.RolePlatformAdmin))
        {
            return true;
        }

        if (user.IsInRole(AuthorizationPolicies.RoleTenantAdmin))
        {
            return Permissions.AllTenantPermissions.Contains(permission);
        }

        if (user.IsInRole(AuthorizationPolicies.RoleTenantUser))
        {
            return Permissions.TenantUserPermissions.Contains(permission);
        }

        return false;
    }
}
