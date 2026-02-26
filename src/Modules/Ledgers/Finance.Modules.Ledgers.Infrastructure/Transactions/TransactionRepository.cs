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

    public async Task<IReadOnlyDictionary<Guid, LinkedTransactionInfo>> GetLinkedInfoByIdsAsync(
        Guid tenantId,
        IEnumerable<Guid> transactionIds,
        CancellationToken cancellationToken = default)
    {
        Guid[] ids = transactionIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<Guid, LinkedTransactionInfo>();
        }

        return await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && ids.Contains(t.Id))
            .Select(t => new { t.Id, t.Amount, t.OccurredAtUtc })
            .ToDictionaryAsync(
                t => t.Id,
                t => new LinkedTransactionInfo(t.Amount, DateOnly.FromDateTime(t.OccurredAtUtc)),
                cancellationToken);
    }

    public async Task<bool> ExistsByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .AnyAsync(t => t.TenantId == tenantId && t.AccountId == accountId, cancellationToken);
    }

    public async Task<decimal> GetBalanceByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        decimal? sum = await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.AccountId == accountId)
            .SumAsync(t => (decimal?)t.Amount, cancellationToken);
        return sum ?? 0m;
    }

    public async Task DeleteAllByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.AccountId == accountId)
            .ExecuteDeleteAsync(cancellationToken);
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

    public async Task<int> CountByTenantAndMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        return await _dbContext.Transactions
            .CountAsync(t => t.TenantId == tenantId && t.OccurredAtUtc >= start && t.OccurredAtUtc < end, cancellationToken);
    }

    public async Task<decimal> GetSpentByCategoryInPeriodAsync(Guid tenantId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        decimal? sum = await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId
                && t.CategoryId == categoryId
                && t.OccurredAtUtc >= start
                && t.OccurredAtUtc < end
                && t.Amount < 0)
            .SumAsync(t => (decimal?)-t.Amount, cancellationToken);

        return sum ?? 0m;
    }

    public async Task<bool> ExistsMatchingAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly occurredDate,
        decimal amount,
        string description,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = occurredDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = occurredDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return await _dbContext.Transactions
            .AnyAsync(t =>
                t.TenantId == tenantId
                && t.AccountId == accountId
                && t.OccurredAtUtc >= fromUtc
                && t.OccurredAtUtc <= toUtc
                && t.Amount == amount
                && t.Description == description
                && t.TransferGroupId == null
                && t.ReversalOfTransactionId == null,
                cancellationToken);
    }

    public void Remove(Transaction transaction)
    {
        _dbContext.Transactions.Remove(transaction);
    }
}
