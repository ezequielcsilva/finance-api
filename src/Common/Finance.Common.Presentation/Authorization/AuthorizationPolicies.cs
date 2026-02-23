using Finance.Common.Application.Authorization;

namespace Finance.Common.Presentation.Authorization;

/// <summary>
/// Named authorization policies and role constants.
/// Para RBAC fino, use as constantes de <see cref="Permissions"/> como policy name.
/// </summary>
public static class AuthorizationPolicies
{
    public const string PlatformAdmin = "PlatformAdmin";
    public const string TenantAdmin = "TenantAdmin";
    public const string TenantUser = "TenantUser";

    public const string RolePlatformAdmin = "platform-admin";
    public const string RoleTenantAdmin = "tenant-admin";
    public const string RoleTenantUser = "tenant-user";
}
