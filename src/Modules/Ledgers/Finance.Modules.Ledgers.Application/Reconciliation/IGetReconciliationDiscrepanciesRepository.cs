using Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;
using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation;

public interface IGetReconciliationDiscrepanciesRepository
{
    Task<IReadOnlyList<ReconciliationDiscrepancyDto>> GetAsync(
        Guid tenantId,
        ReconciliationDiscrepancyStatus? status,
        Guid? accountId,
        CancellationToken cancellationToken = default);
}

public sealed record ReconciliationDiscrepancyDto(
    Guid Id,
    Guid AccountId,
    int DiscrepancyType,
    decimal Amount,
    DateOnly OccurredDate,
    string Description,
    DateTime DetectedAtUtc,
    int Status,
    string TransactionIdsJson);
