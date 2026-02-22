using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed class GetPlannedTransactionsHandler : IQueryHandler<GetPlannedTransactionsQuery, IReadOnlyList<PlannedTransactionResponse>>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetPlannedTransactionsHandler(IPlannedTransactionRepository plannedTransactionRepository, ICurrentTenant currentTenant)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<PlannedTransactionResponse>>> Handle(GetPlannedTransactionsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<PlannedTransaction> planned = await _plannedTransactionRepository.GetByTenantLedgerYearMonthAsync(
            tenantId,
            request.LedgerId,
            request.Year,
            request.Month,
            cancellationToken);

        var response = planned
            .Select(p => new PlannedTransactionResponse(
                p.Id,
                p.LedgerId,
                p.Amount,
                p.PlannedDate,
                p.SourceType,
                p.SourceId,
                p.Status,
                p.LinkedTransactionId))
            .ToList();

        return Result.Success<IReadOnlyList<PlannedTransactionResponse>>(response);
    }
}
