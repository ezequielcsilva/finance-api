using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Infrastructure.Webhooks;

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
            .GetActiveByTenantAndEventAsync(tenantId, eventType, cancellationToken);

        foreach (WebhookSubscription subscription in subscriptions)
        {
            WebhookDelivery delivery = WebhookDelivery.CreatePending(
                tenantId,
                subscription.Id,
                eventType,
                payloadJson);
            await deliveryRepository.AddAsync(delivery, cancellationToken);
        }

        if (subscriptions.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
