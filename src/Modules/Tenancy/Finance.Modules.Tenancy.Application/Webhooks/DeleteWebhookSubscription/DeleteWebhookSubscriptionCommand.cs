using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Webhooks.DeleteWebhookSubscription;

public sealed record DeleteWebhookSubscriptionCommand(Guid Id) : ICommand;
