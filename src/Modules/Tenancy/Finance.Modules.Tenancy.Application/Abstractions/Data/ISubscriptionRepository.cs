using Finance.Modules.Tenancy.Domain.Subscriptions;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetActiveByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<Subscription?> GetByExternalSubscriptionIdAsync(string externalSubscriptionId, CancellationToken cancellationToken = default);

    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
