using System.Diagnostics.CodeAnalysis;

namespace Finance.Modules.Tenants.Application.Webhooks.GetWebhookSubscriptions;

[SuppressMessage("Design", "CA1054:URI parameters should not be strings", Justification = "Webhook URL in response")]
public sealed record WebhookSubscriptionResponse(
    Guid Id,
    string Url,
    string[] Events,
    bool IsActive,
    DateTime CreatedAtUtc);
