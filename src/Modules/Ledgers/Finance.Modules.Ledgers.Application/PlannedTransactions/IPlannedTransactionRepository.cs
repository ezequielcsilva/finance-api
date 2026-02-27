using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions;

public interface IPlannedTransactionRepository
{
    Task AddAsync(PlannedTransaction plannedTransaction, CancellationToken cancellationToken = default);
    Task<PlannedTransaction?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannedTransaction>> GetByTenantLedgerYearMonthAsync(Guid tenantId, Guid? ledgerId, int year, int month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannedTransaction>> GetPendingByDateAsync(Guid tenantId, DateOnly upTo, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySourceLedgerAndDateAsync(Guid tenantId, string sourceType, Guid sourceId, Guid ledgerId, DateOnly plannedDate, CancellationToken cancellationToken = default);
    Task DeletePendingBySourceAsync(Guid tenantId, string sourceType, Guid sourceId, CancellationToken cancellationToken = default);
}
