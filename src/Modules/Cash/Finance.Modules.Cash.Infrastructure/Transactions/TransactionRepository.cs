using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Transactions;

internal sealed class TransactionRepository : ITransactionRepository
{
    private readonly CashDbContext _dbContext;

    public TransactionRepository(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .AnyAsync(t => t.TenantId == tenantId && t.Id == transactionId, cancellationToken)
;
    }

    public async Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == transactionId, cancellationToken);
    }

    public async Task<Transaction?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.Id == transactionId)
            .Join(_dbContext.Accounts,
                t => t.AccountId,
                a => a.Id,
                (t, a) => new { Transaction = t, Account = a })
            .Where(x => x.Account.TenantId == tenantId && x.Account.LedgerId == ledgerId)
            .Select(x => x.Transaction)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public void Remove(Transaction transaction)
    {
        _dbContext.Transactions.Remove(transaction);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
    }

    public async Task AddTagsAsync(Guid transactionId, IReadOnlyList<Guid> tagIds, CancellationToken cancellationToken = default)
    {
        if (tagIds.Count == 0)
        {
            return;
        }

        foreach (Guid tagId in tagIds)
        {
            await _dbContext.TransactionTags.AddAsync(new TransactionTag(transactionId, tagId), cancellationToken);
        }
    }

    public async Task<int> CountByTenantAndMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default)
    {
        DateTime fromUtc = new(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime toUtc = fromUtc.AddMonths(1).AddTicks(-1);
        return await _dbContext.Transactions
            .CountAsync(t => t.TenantId == tenantId && t.OccurredAtUtc >= fromUtc && t.OccurredAtUtc <= toUtc, cancellationToken)
;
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
            .ToListAsync(cancellationToken)
;

        return (items, totalCount);
    }

    public async Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByTenantAndDateRangeAsync(
        Guid tenantId,
        Guid? accountId,
        DateOnly from,
        DateOnly to,
        int take,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        IQueryable<Transaction> query = _dbContext.Transactions
            .Where(t => t.TenantId == tenantId
                && t.OccurredAtUtc >= fromUtc
                && t.OccurredAtUtc <= toUtc);

        if (accountId.HasValue && accountId.Value != Guid.Empty)
        {
            query = query.Where(t => t.AccountId == accountId.Value);
        }

        query = query.OrderByDescending(t => t.OccurredAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<Transaction> items = await query
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyDictionary<Guid, IReadOnlyList<Guid>>> GetTagIdsByTransactionIdsAsync(
        IReadOnlyList<Guid> transactionIds,
        CancellationToken cancellationToken = default)
    {
        if (transactionIds.Count == 0)
        {
            return new Dictionary<Guid, IReadOnlyList<Guid>>();
        }

        List<TransactionTag> tags = await _dbContext.TransactionTags
            .Where(tt => transactionIds.Contains(tt.TransactionId))
            .ToListAsync(cancellationToken)
;

        return tags
            .GroupBy(tt => tt.TransactionId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<Guid>)g.Select(tt => tt.TagId).ToList());
    }
}
