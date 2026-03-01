namespace Finance.Modules.Tenancy.Domain.Billing;

/// <summary>
/// Evento de webhook processado (idempotência). Provider-agnostic.
/// </summary>
public sealed class BillingWebhookEvent
{
    public Guid Id { get; set; }
    public string ProviderKey { get; set; } = string.Empty;
    public string ExternalEventId { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; }
}
