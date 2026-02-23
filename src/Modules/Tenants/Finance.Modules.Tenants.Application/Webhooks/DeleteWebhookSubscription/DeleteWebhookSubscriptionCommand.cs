using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.Webhooks.DeleteWebhookSubscription;

public sealed record DeleteWebhookSubscriptionCommand(Guid Id) : ICommand;
