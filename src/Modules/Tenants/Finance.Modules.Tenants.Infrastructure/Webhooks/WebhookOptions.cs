namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class WebhookOptions
{
    public const string SectionName = "Webhooks";

    public int DeliveryJobIntervalSeconds { get; set; } = 60;
}
