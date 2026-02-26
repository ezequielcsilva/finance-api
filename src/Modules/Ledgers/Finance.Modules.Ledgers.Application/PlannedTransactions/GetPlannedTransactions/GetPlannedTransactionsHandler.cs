using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed class GetPlannedTransactionsHandler : IQueryHandler<GetPlannedTransactionsQuery, IReadOnlyList<PlannedTransactionResponse>>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetPlannedTransactionsHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        ITransactionRepository transactionRepository,
        ICurrentTenant currentTenant)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _transactionRepository = transactionRepository;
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

        Guid[] linkedIds = planned
            .Where(p => p.LinkedTransactionId.HasValue)
            .Select(p => p.LinkedTransactionId!.Value)
            .Distinct()
            .ToArray();

        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo = await _transactionRepository.GetLinkedInfoByIdsAsync(
            tenantId,
            linkedIds,
            cancellationToken);

        var response = planned
            .Select(p => BuildResponse(p, linkedInfo))
            .ToList();

        return Result.Success<IReadOnlyList<PlannedTransactionResponse>>(response);
    }

    private static PlannedTransactionResponse BuildResponse(
        PlannedTransaction p,
        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo)
    {
        decimal? linkedAmount = null;
        DateOnly? linkedOccurredAt = null;
        decimal? amountVariance = null;
        int? dateVarianceDays = null;

        if (p.LinkedTransactionId.HasValue && linkedInfo.TryGetValue(p.LinkedTransactionId.Value, out LinkedTransactionInfo info))
        {
            linkedAmount = info.Amount;
            linkedOccurredAt = info.OccurredAt;
            amountVariance = info.Amount - p.Amount;
            dateVarianceDays = (info.OccurredAt.ToDateTime(TimeOnly.MinValue) - p.PlannedDate.ToDateTime(TimeOnly.MinValue)).Days;
        }

        return new PlannedTransactionResponse(
            p.Id,
            p.LedgerId,
            p.Amount,
            p.PlannedDate,
            p.SourceType,
            p.SourceId,
            p.Status,
            p.LinkedTransactionId,
            linkedAmount,
            linkedOccurredAt,
            amountVariance,
            dateVarianceDays);
    }
}
