using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenants.Infrastructure.Subscriptions;

internal sealed class SubscriptionRepository : ISubscriptionRepository
{
    private readonly TenancyDbContext _dbContext;

    public SubscriptionRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Subscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Subscriptions
            .IgnoreQueryFilters()
            .Where(s => s.TenantId == tenantId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.StartedAtUtc)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        await _dbContext.Subscriptions.AddAsync(subscription, cancellationToken).ConfigureAwait(false);
    }
}
