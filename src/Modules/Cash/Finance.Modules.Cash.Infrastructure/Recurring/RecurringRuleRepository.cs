using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class RecurringRuleRepository(CashDbContext dbContext) : IRecurringRuleRepository
{
    public async Task AddAsync(RecurringRule rule, CancellationToken cancellationToken = default)
    {
        await dbContext.RecurringRules.AddAsync(rule, cancellationToken);
    }

    public async Task<RecurringRule?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.RecurringRules
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<RecurringRule>> GetDueRulesAsync(DateTime upToUtc, CancellationToken cancellationToken = default)
    {
        return await dbContext.RecurringRules
            .IgnoreQueryFilters()
            .Where(r => r.IsActive && r.NextOccurrenceUtc <= upToUtc && r.NextOccurrenceUtc < DateTime.MaxValue)
            .OrderBy(r => r.NextOccurrenceUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RecurringRule>> GetByTenantAsync(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<RecurringRule> query = dbContext.RecurringRules.Where(r => r.TenantId == tenantId);

        if (accountId.HasValue)
        {
            query = query.Where(r => r.AccountId == accountId.Value);
        }

        if (creditCardId.HasValue)
        {
            query = query.Where(r => r.CreditCardId == creditCardId.Value);
        }

        if (!includeInactive)
        {
            query = query.Where(r => r.IsActive);
        }

        return await query.OrderBy(r => r.NextOccurrenceUtc).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RecurringRule>> GetActiveForProjectionAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await dbContext.RecurringRules
            .Where(r => r.TenantId == tenantId && r.IsActive && r.NextOccurrenceUtc < DateTime.MaxValue)
            .OrderBy(r => r.NextOccurrenceUtc)
            .ToListAsync(cancellationToken);
    }
}
