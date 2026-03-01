using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Abstractions.Webhooks;

public interface IWebhookDeliveryRepository
{
    Task AddAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDelivery>> GetPendingAsync(int limit, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDelivery>> GetBySubscriptionIdAsync(Guid tenantId, Guid subscriptionId, int limit, CancellationToken cancellationToken = default);
}
