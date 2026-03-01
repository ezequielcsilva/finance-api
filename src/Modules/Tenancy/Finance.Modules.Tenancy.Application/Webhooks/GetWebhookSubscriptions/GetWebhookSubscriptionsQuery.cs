using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Webhooks.GetWebhookSubscriptions;

public sealed record GetWebhookSubscriptionsQuery : IQuery<IReadOnlyList<WebhookSubscriptionResponse>>;
