using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;

namespace Finance.Modules.Tenancy.Application.Plans.GetAdminPlans;

internal sealed class GetAdminPlansHandler(IPlanRepository planRepository)
    : IQueryHandler<GetAdminPlansQuery, IReadOnlyList<AdminPlanDto>>
{
    public async Task<Result<IReadOnlyList<AdminPlanDto>>> Handle(
        GetAdminPlansQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Plan> plans = await planRepository.GetAllPlansAsync(cancellationToken);
        IReadOnlyList<AdminPlanDto> result = plans.Select(Map).ToList();
        return Result.Success(result);
    }

    private static AdminPlanDto Map(Plan p)
    {
        AdminPlanEntitlementsDto? entitlements = p.Entitlements is not null
            ? new AdminPlanEntitlementsDto(
                p.Entitlements.MaxPfLedgers,
                p.Entitlements.MaxBusinessLedgers,
                p.Entitlements.MaxAccounts,
                p.Entitlements.MaxCards,
                p.Entitlements.MaxTransactionsPerMonth,
                p.Entitlements.MaxBusinessTransactionsPerMonth,
                p.Entitlements.FeaturePjReportingEnabled,
                p.Entitlements.FeatureAttachmentsEnabled,
                p.Entitlements.FeatureImportEnabled,
                p.Entitlements.FeatureWebhooksEnabled,
                p.Entitlements.FeatureAdvancedProjectionEnabled,
                p.Entitlements.FeatureBusinessLedgerEnabled,
                p.Entitlements.FeatureFullPjEnabled)
            : null;

        return new AdminPlanDto(
            p.Id,
            p.Code,
            p.Name,
            p.IsActive,
            p.SortOrder,
            p.StripeProductId,
            p.StripePriceId,
            p.CreatedAtUtc,
            entitlements);
    }
}
