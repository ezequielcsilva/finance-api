using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Webhooks;

public interface IWebhookDeliveryRepository
{
    Task AddAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDelivery>> GetPendingAsync(int limit, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDelivery>> GetBySubscriptionIdAsync(Guid tenantId, Guid subscriptionId, int limit, CancellationToken cancellationToken = default);
}
