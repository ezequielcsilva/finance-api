using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Subscriptions;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
