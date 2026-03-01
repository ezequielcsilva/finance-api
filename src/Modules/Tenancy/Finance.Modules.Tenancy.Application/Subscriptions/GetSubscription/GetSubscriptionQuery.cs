using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Subscriptions.GetSubscription;

public sealed record GetSubscriptionQuery(Guid TenantId) : IQuery<SubscriptionResponse?>;
