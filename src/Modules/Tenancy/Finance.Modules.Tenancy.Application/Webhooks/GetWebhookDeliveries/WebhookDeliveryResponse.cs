using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Webhooks.GetWebhookDeliveries;

public sealed record WebhookDeliveryResponse(
    Guid Id,
    string EventType,
    int AttemptCount,
    WebhookDeliveryStatus Status,
    DateTime CreatedAtUtc,
    DateTime? LastAttemptAtUtc,
    int? ResponseStatusCode,
    string? ErrorMessage);
