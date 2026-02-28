using Finance.Common.Application.Features;
using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Domain;
using Microsoft.AspNetCore.Http;

namespace Finance.Modules.Tenants.Infrastructure.Features;

internal sealed class FeatureChecker : IFeatureChecker
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISubscriptionRepository _subscriptionRepository;

    public FeatureChecker(
        IHttpContextAccessor httpContextAccessor,
        ICurrentTenant currentTenant,
        ISubscriptionRepository subscriptionRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentTenant = currentTenant;
        _subscriptionRepository = subscriptionRepository;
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

        Subscription? subscription = await _subscriptionRepository.GetActiveByTenantIdAsync(tenantId.Value, cancellationToken).ConfigureAwait(false);
        Plan plan = subscription?.Plan ?? Plan.Free;

        return feature switch
        {
            FeatureNames.Advice => plan != Plan.Free,
            FeatureNames.Import => plan == Plan.Business,
            FeatureNames.Webhooks => plan == Plan.Business,
            FeatureNames.AdvancedProjection => plan is Plan.Pro or Plan.Business,
            FeatureNames.BusinessLedger => plan is Plan.Pro or Plan.Business,
            _ => false
        };
    }

    public string GetDeniedMessage(string feature)
    {
        return $"Feature '{feature}' requires a premium plan. Upgrade to Pro or Business to unlock.";
    }
}
