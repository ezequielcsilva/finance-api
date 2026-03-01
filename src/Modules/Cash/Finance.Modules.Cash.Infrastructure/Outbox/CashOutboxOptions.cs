namespace Finance.Modules.Cash.Infrastructure.Outbox;

internal sealed class CashOutboxOptions
{
    public const string SectionName = "Cash:Outbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
