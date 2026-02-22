using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Transactions;

internal sealed class TransactionRepository : ITransactionRepository
{
    private readonly LedgerDbContext _dbContext;

    public TransactionRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
    }

    public async Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == transactionId, cancellationToken);
    }

    public async Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByAccountAndDateRangeAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly from,
        DateOnly to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        IQueryable<Transaction> query = _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.AccountId == accountId
                && t.OccurredAtUtc >= fromUtc && t.OccurredAtUtc <= toUtc)
            .OrderByDescending(t => t.OccurredAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<Transaction> items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
