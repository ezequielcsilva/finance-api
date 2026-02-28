using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;

public sealed class GetInstallmentPlansHandler : IQueryHandler<GetInstallmentPlansQuery, IReadOnlyList<InstallmentPlanResponse>>
{
    private readonly IInstallmentPlanRepository _repository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetInstallmentPlansHandler(
        IInstallmentPlanRepository repository,
        IInstallmentSettlementRepository settlementRepository,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _settlementRepository = settlementRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<InstallmentPlanResponse>>> Handle(GetInstallmentPlansQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<InstallmentPlan> plans = await _repository.GetByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);

        var response = new List<InstallmentPlanResponse>();
        foreach (InstallmentPlan p in plans)
        {
            decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(p.Id, cancellationToken).ConfigureAwait(false);
            IReadOnlyList<int> settledNumbers = await _settlementRepository.GetSettledInstallmentNumbersAsync(p.Id, cancellationToken).ConfigureAwait(false);
            decimal remaining = p.GetRemainingBalance(totalSettled);

            response.Add(new InstallmentPlanResponse(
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
                p.CreatedAtUtc,
                totalSettled,
                remaining,
                settledNumbers.Count));
        }

        return Result.Success<IReadOnlyList<InstallmentPlanResponse>>(response);
    }
}
