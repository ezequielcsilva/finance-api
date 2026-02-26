using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;

public sealed class GetInstallmentPlansHandler : IQueryHandler<GetInstallmentPlansQuery, IReadOnlyList<InstallmentPlanResponse>>
{
    private readonly IInstallmentPlanRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetInstallmentPlansHandler(IInstallmentPlanRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<InstallmentPlanResponse>>> Handle(GetInstallmentPlansQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<InstallmentPlan> plans = await _repository.GetByTenantAsync(tenantId, cancellationToken);

        var response = plans
            .Select(p => new InstallmentPlanResponse(
                p.Id,
                p.LedgerId,
                p.AccountId,
                p.Kind,
                p.Description,
                p.CategoryId,
                p.TotalAmount,
                p.InstallmentCount,
                p.PurchaseDate,
                p.FirstInstallmentDate,
                p.CreatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<InstallmentPlanResponse>>(response);
    }
}
