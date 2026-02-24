namespace Finance.Modules.Tenants.Infrastructure.Outbox;

internal sealed class OutboxOptions
{
    public const string SectionName = "Tenancy:Outbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
