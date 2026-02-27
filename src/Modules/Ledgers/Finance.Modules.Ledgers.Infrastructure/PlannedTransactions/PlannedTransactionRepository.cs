using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.PlannedTransactions;

internal sealed class PlannedTransactionRepository : IPlannedTransactionRepository
{
    private readonly LedgerDbContext _dbContext;

    public PlannedTransactionRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(PlannedTransaction plannedTransaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.PlannedTransactions.AddAsync(plannedTransaction, cancellationToken);
    }

    public async Task<PlannedTransaction?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PlannedTransactions
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<PlannedTransaction>> GetPendingByDateAsync(Guid tenantId, DateOnly upTo, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PlannedTransactions
            .Where(p => p.TenantId == tenantId && p.Status == PlannedTransactionStatus.Planned && p.PlannedDate <= upTo)
            .OrderBy(p => p.PlannedDate)
            .ThenBy(p => p.Amount)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PlannedTransaction>> GetByTenantLedgerYearMonthAsync(Guid tenantId, Guid? ledgerId, int year, int month, CancellationToken cancellationToken = default)
    {
        var startDate = new DateOnly(year, month, 1);
        DateOnly endDate = startDate.AddMonths(1).AddDays(-1);

        IQueryable<PlannedTransaction> query = _dbContext.PlannedTransactions
            .Where(p => p.TenantId == tenantId && p.PlannedDate >= startDate && p.PlannedDate <= endDate);

        if (ledgerId.HasValue)
        {
            query = query.Where(p => p.LedgerId == ledgerId.Value);
        }

        return await query.OrderBy(p => p.PlannedDate).ThenBy(p => p.Amount).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsBySourceLedgerAndDateAsync(Guid tenantId, string sourceType, Guid sourceId, Guid ledgerId, DateOnly plannedDate, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PlannedTransactions
            .AnyAsync(
                p => p.TenantId == tenantId
                    && p.SourceType == sourceType
                    && p.SourceId == sourceId
                    && p.LedgerId == ledgerId
                    && p.PlannedDate == plannedDate,
                cancellationToken);
    }

    public async Task DeletePendingBySourceAsync(Guid tenantId, string sourceType, Guid sourceId, CancellationToken cancellationToken = default)
    {
        await _dbContext.PlannedTransactions
            .Where(p =>
                p.TenantId == tenantId
                && p.SourceType == sourceType
                && p.SourceId == sourceId
                && p.Status == PlannedTransactionStatus.Planned)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
