using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation;

public interface IReconciliationRepository
{
    Task<ReconciliationDiscrepancy?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsPendingForTransactionGroupAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly occurredDate,
        decimal amount,
        string description,
        CancellationToken cancellationToken = default);

    Task AddAsync(ReconciliationDiscrepancy discrepancy, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<ReconciliationDiscrepancy> discrepancies, CancellationToken cancellationToken = default);
}
