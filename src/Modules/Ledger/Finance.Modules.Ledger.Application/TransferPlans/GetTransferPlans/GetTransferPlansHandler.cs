using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.TransferPlans;

namespace Finance.Modules.Ledger.Application.TransferPlans.GetTransferPlans;

public sealed class GetTransferPlansHandler : IQueryHandler<GetTransferPlansQuery, IReadOnlyList<TransferPlanResponse>>
{
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetTransferPlansHandler(ITransferPlanRepository transferPlanRepository, ICurrentTenant currentTenant)
    {
        _transferPlanRepository = transferPlanRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<TransferPlanResponse>>> Handle(GetTransferPlansQuery request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var plans = await _transferPlanRepository.GetByTenantAsync(tenantId, cancellationToken);

        var response = plans
            .Select(p => new TransferPlanResponse(
                p.Id,
                p.FromLedgerId,
                p.ToLedgerId,
                p.RuleType,
                p.DayOfMonth,
                p.AmountType,
                p.FixedAmount,
                p.TransferKind,
                p.IsEnabled))
            .ToList();

        return Result.Success<IReadOnlyList<TransferPlanResponse>>(response);
    }
}
