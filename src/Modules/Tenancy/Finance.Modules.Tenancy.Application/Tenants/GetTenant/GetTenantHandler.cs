using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Entitlements;

namespace Finance.Modules.Tenancy.Application.Tenants.GetTenant;

internal sealed class GetTenantHandler(
    ITenantRepository tenantRepository,
    IEntitlementsProvider entitlementsProvider,
    ISubscriptionRepository subscriptionRepository) : IQueryHandler<GetTenantQuery, TenantDetailDto?>
{
    public async Task<Result<TenantDetailDto?>> Handle(
        GetTenantQuery request,
        CancellationToken cancellationToken)
    {
        Domain.Tenants.Tenant? tenant = await tenantRepository.GetByIdAsync(request.TenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Success<TenantDetailDto?>(null);
        }

        EntitlementsResult? entitlements = await entitlementsProvider.GetEntitlementsAsync(request.TenantId, cancellationToken);
        Domain.Subscriptions.Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(request.TenantId, cancellationToken);

        TenantSubscriptionDto? subscriptionDto = null;
        if (entitlements is not null && subscription is not null)
        {
            subscriptionDto = new TenantSubscriptionDto(
                entitlements.PlanCode,
                GetPlanDisplayName(entitlements.PlanCode),
                (int)subscription.Status,
                subscription.CurrentPeriodStartUtc,
                subscription.CurrentPeriodEndUtc,
                subscription.CancelAtPeriodEnd);
        }

        var result = new TenantDetailDto(tenant.Id, tenant.Name, tenant.CreatedAtUtc, subscriptionDto);
        return Result.Success<TenantDetailDto?>(result);
    }

    private static string GetPlanDisplayName(string code) => code switch
    {
        "FREE" => "Free",
        "PF_PLUS" => "PF+",
        "BUSINESS" => "Business",
        "BUSINESS_PLUS" => "Business+",
        _ => code
    };
}
