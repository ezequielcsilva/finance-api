using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Webhooks.GetWebhookDeliveries;

public sealed record WebhookDeliveryResponse(
    Guid Id,
    string EventType,
    int AttemptCount,
    WebhookDeliveryStatus Status,
    DateTime CreatedAtUtc,
    DateTime? LastAttemptAtUtc,
    int? ResponseStatusCode,
    string? ErrorMessage);
