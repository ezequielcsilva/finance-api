using System.Diagnostics.CodeAnalysis;
using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.Webhooks.CreateWebhookSubscription;

[SuppressMessage("Design", "CA1054:URI parameters should not be strings", Justification = "Webhook URL from API payload")]
public sealed record CreateWebhookSubscriptionCommand(
    string Url,
    string Secret,
    string[] Events) : ICommand<Guid>;
