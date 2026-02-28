using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class WebhookEnqueueService(
    IScopedTenantContext tenantContext,
    IWebhookSubscriptionRepository subscriptionRepository,
    IWebhookDeliveryRepository deliveryRepository,
    IUnitOfWork unitOfWork) : IWebhookEnqueueService
{
    public async Task EnqueueAsync(Guid tenantId, string eventType, string payloadJson, CancellationToken cancellationToken = default)
    {
        tenantContext.Set(tenantId);

        var subscriptions = await subscriptionRepository
            .GetActiveByTenantAndEventAsync(tenantId, eventType, cancellationToken).ConfigureAwait(false);

        foreach (WebhookSubscription subscription in subscriptions)
        {
            WebhookDelivery delivery = WebhookDelivery.CreatePending(
                tenantId,
                subscription.Id,
                eventType,
                payloadJson);
            await deliveryRepository.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        }

        if (subscriptions.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
