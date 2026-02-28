using Finance.Modules.Ledgers.Application.Reconciliation;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

internal sealed class ReconciliationRepository : IReconciliationRepository
{
    private readonly LedgerDbContext _dbContext;

    public ReconciliationRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ReconciliationDiscrepancy?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<ReconciliationDiscrepancy>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Id == id, cancellationToken)
;
    }

    public async Task<bool> ExistsPendingForTransactionGroupAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly occurredDate,
        decimal amount,
        string description,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<ReconciliationDiscrepancy>()
            .IgnoreQueryFilters()
            .AnyAsync(r =>
                r.TenantId == tenantId
                && r.AccountId == accountId
                && r.OccurredDate == occurredDate
                && r.Amount == amount
                && r.Description == description
                && r.Status == ReconciliationDiscrepancyStatus.Pending,
                cancellationToken)
;
    }

    public async Task AddAsync(ReconciliationDiscrepancy discrepancy, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<ReconciliationDiscrepancy>().AddAsync(discrepancy, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<ReconciliationDiscrepancy> discrepancies, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<ReconciliationDiscrepancy>().AddRangeAsync(discrepancies, cancellationToken);
    }
}
