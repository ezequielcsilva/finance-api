using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Abstractions.Webhooks;

public interface IWebhookSubscriptionRepository
{
    Task<WebhookSubscription?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookSubscription>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookSubscription>> GetActiveByTenantAndEventAsync(Guid tenantId, string eventType, CancellationToken cancellationToken = default);

    Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default);
}
