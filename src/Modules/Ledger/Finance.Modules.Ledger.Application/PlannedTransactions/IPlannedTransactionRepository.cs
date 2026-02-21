using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.PlannedTransactions;

public interface IPlannedTransactionRepository
{
    Task AddAsync(PlannedTransaction plannedTransaction, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannedTransaction>> GetByTenantLedgerYearMonthAsync(Guid tenantId, Guid? ledgerId, int year, int month, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySourceLedgerAndDateAsync(Guid tenantId, string sourceType, Guid sourceId, Guid ledgerId, DateOnly plannedDate, CancellationToken cancellationToken = default);
}
