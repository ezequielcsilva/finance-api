using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.Webhooks.GetWebhookDeliveries;

public sealed record GetWebhookDeliveriesQuery(
    Guid SubscriptionId,
    int Limit = 50) : IQuery<IReadOnlyList<WebhookDeliveryResponse>>;
