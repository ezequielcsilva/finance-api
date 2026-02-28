using Finance.Modules.Ledgers.Application.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

internal sealed class GetPotentialDuplicatesRepository : IGetPotentialDuplicatesRepository
{
    private readonly LedgerDbContext _dbContext;

    public GetPotentialDuplicatesRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PotentialDuplicateGroup>> GetPotentialDuplicatesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        // Find transactions grouped by (TenantId, AccountId, Date, Amount, Description)
        // Exclude transfers (TransferGroupId is not null) and reversals
        // Uses exact description match - bank exports typically preserve exact strings for duplicate detection
        var groups = await _dbContext.Transactions
            .IgnoreQueryFilters()
            .Where(t => t.TransferGroupId == null
                        && t.ReversalOfTransactionId == null
                        && t.OccurredAtUtc >= fromUtc
                        && t.OccurredAtUtc <= toUtc)
            .GroupBy(t => new
            {
                t.TenantId,
                t.AccountId,
                OccurredDate = DateOnly.FromDateTime(t.OccurredAtUtc),
                t.Amount,
                t.Description
            })
            .Where(g => g.Count() > 1)
            .Select(g => new
            {
                g.Key.TenantId,
                g.Key.AccountId,
                g.Key.OccurredDate,
                g.Key.Amount,
                g.Key.Description,
                TransactionIds = g.Select(t => t.Id).ToList()
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return groups
            .Select(g => new PotentialDuplicateGroup(
                g.TenantId,
                g.AccountId,
                g.OccurredDate,
                g.Amount,
                g.Description,
                g.TransactionIds))
            .ToList();
    }
}
