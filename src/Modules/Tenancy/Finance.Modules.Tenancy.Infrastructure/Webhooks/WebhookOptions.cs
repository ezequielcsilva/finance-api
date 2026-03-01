namespace Finance.Modules.Tenancy.Infrastructure.Webhooks;

internal sealed class WebhookOptions
{
    public const string SectionName = "Webhooks";

    public int DeliveryJobIntervalSeconds { get; set; } = 60;
}
