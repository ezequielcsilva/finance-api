using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.Webhooks.GetWebhookSubscriptions;

public sealed record GetWebhookSubscriptionsQuery : IQuery<IReadOnlyList<WebhookSubscriptionResponse>>;
