using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Subscriptions;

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
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Subscription?> GetByExternalSubscriptionIdAsync(string externalSubscriptionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Subscriptions
            .IgnoreQueryFilters()
            .Where(s => s.StripeSubscriptionId == externalSubscriptionId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        await _dbContext.Subscriptions.AddAsync(subscription, cancellationToken);
    }
}
