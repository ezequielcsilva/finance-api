using Finance.Common.Application.Features;
using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Modules.Tenancy.Application.Entitlements;
using Microsoft.AspNetCore.Http;

namespace Finance.Modules.Tenancy.Infrastructure.Features;

internal sealed class FeatureChecker : IFeatureChecker
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICurrentTenant _currentTenant;
    private readonly IEntitlementsProvider _entitlementsProvider;

    public FeatureChecker(
        IHttpContextAccessor httpContextAccessor,
        ICurrentTenant currentTenant,
        IEntitlementsProvider entitlementsProvider)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentTenant = currentTenant;
        _entitlementsProvider = entitlementsProvider;
    }

    public async Task<bool> IsAllowedAsync(string feature, CancellationToken cancellationToken = default)
    {
        if (_httpContextAccessor.HttpContext?.User.IsInRole(AuthorizationPolicies.RolePlatformAdmin) == true)
        {
            return true;
        }

        Guid? tenantId = _currentTenant.TenantId;
        if (!tenantId.HasValue)
        {
            return false;
        }

        EntitlementsResult? entitlements = await _entitlementsProvider.GetEntitlementsAsync(tenantId.Value, cancellationToken);
        if (entitlements is null)
        {
            return false;
        }

        return entitlements.FeatureFlags.TryGetValue(feature, out bool enabled) && enabled;
    }

    public string GetDeniedMessage(string feature)
    {
        return $"Feature '{feature}' requires a premium plan. Upgrade to Pro or Business to unlock.";
    }
}
