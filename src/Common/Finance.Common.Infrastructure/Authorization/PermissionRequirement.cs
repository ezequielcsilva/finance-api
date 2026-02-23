using Microsoft.AspNetCore.Authorization;

namespace Finance.Common.Infrastructure.Authorization;

/// <summary>
/// Requisito de autorização que exige uma permissão específica.
/// </summary>
public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}
