using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Cash.Infrastructure.Database;
using Finance.Modules.Pockets.Application.Pockets;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountTransactionsReader : IAccountTransactionsReader
{
    private readonly CashDbContext _dbContext;

    public AccountTransactionsReader(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AccountTransactionsResult> GetByAccountAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly? from,
        DateOnly? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        DateOnly fromDate = from ?? DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1));
        DateOnly toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromUtc = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = toDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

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

        if (items.Count == 0)
        {
            return new AccountTransactionsResult([], 0, page, pageSize);
        }

        IReadOnlyList<Guid> transactionIds = items.Select(t => t.Id).ToList();
        List<TransactionTag> tags = await _dbContext.TransactionTags
            .Where(tt => transactionIds.Contains(tt.TransactionId))
            .ToListAsync(cancellationToken)
;

        var tagIdsByTransaction = tags
            .GroupBy(tt => tt.TransactionId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<Guid>)g.Select(tt => tt.TagId).ToList());

        var dtos = items
            .Select(t => new AccountTransactionItemDto(
                t.Id,
                t.Amount,
                t.Description,
                t.OccurredAtUtc,
                t.CategoryId,
                t.TransferGroupId,
                t.TransferKind,
                t.Notes,
                tagIdsByTransaction.TryGetValue(t.Id, out IReadOnlyList<Guid>? ids) ? ids : []))
            .ToList();

        return new AccountTransactionsResult(dtos, totalCount, page, pageSize);
    }
}
