using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;

public sealed record ReconciliationDiscrepancyResponse(
    Guid Id,
    Guid AccountId,
    ReconciliationDiscrepancyType DiscrepancyType,
    decimal Amount,
    DateOnly OccurredDate,
    string Description,
    DateTime DetectedAtUtc,
    ReconciliationDiscrepancyStatus Status,
    IReadOnlyList<Guid> TransactionIds);
