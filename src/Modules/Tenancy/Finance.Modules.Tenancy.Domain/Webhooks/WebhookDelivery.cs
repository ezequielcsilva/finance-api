using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Webhooks;

/// <summary>
/// Entrega de um evento a um endpoint webhook. Usado para retries e trilha de auditoria.
/// </summary>
public sealed class WebhookDelivery : Entity, ITenantEntity
{
    private const int MaxAttempts = 5;

    private WebhookDelivery()
    {
    }

    private WebhookDelivery(
        Guid id,
        Guid tenantId,
        Guid subscriptionId,
        string eventType,
        string payloadJson,
        int attemptCount,
        WebhookDeliveryStatus status,
        DateTime createdAtUtc,
        DateTime? nextRetryAtUtc,
        int? responseStatusCode,
        string? responseBody,
        string? errorMessage)
    {
        Id = id;
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        EventType = eventType;
        PayloadJson = payloadJson;
        AttemptCount = attemptCount;
        Status = status;
        CreatedAtUtc = createdAtUtc;
        NextRetryAtUtc = nextRetryAtUtc;
        ResponseStatusCode = responseStatusCode;
        ResponseBody = responseBody;
        ErrorMessage = errorMessage;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid SubscriptionId { get; private set; }

    public WebhookSubscription? Subscription { get; init; }

    public string EventType { get; private set; } = string.Empty;

    public string PayloadJson { get; private set; } = string.Empty;

    public int AttemptCount { get; private set; }

    public WebhookDeliveryStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? NextRetryAtUtc { get; private set; }

    public DateTime? LastAttemptAtUtc { get; private set; }

    public int? ResponseStatusCode { get; private set; }

    public string? ResponseBody { get; private set; }

    public string? ErrorMessage { get; private set; }

    public static WebhookDelivery CreatePending(Guid tenantId, Guid subscriptionId, string eventType, string payloadJson)
    {
        return new WebhookDelivery(
            Guid.NewGuid(),
            tenantId,
            subscriptionId,
            eventType,
            payloadJson,
            0,
            WebhookDeliveryStatus.Pending,
            DateTime.UtcNow,
            DateTime.UtcNow,
            null,
            null,
            null);
    }

    public void RecordSuccess(int statusCode, string? responseBody)
    {
        Status = WebhookDeliveryStatus.Succeeded;
        AttemptCount++;
        LastAttemptAtUtc = DateTime.UtcNow;
        NextRetryAtUtc = null;
        ResponseStatusCode = statusCode;
        ResponseBody = responseBody;
        ErrorMessage = null;
    }

    public void RecordFailure(int? statusCode, string? responseBody, string errorMessage, DateTime nextRetryAt)
    {
        AttemptCount++;
        LastAttemptAtUtc = DateTime.UtcNow;
        ResponseStatusCode = statusCode;
        ResponseBody = responseBody;
        ErrorMessage = errorMessage;

        if (AttemptCount >= MaxAttempts)
        {
            Status = WebhookDeliveryStatus.Failed;
            NextRetryAtUtc = null;
        }
        else
        {
            Status = WebhookDeliveryStatus.Pending;
            NextRetryAtUtc = nextRetryAt;
        }
    }
}
