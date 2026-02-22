namespace Finance.Modules.Ledgers.Infrastructure.Outbox;

internal sealed class OutboxOptions
{
    public const string SectionName = "Ledger:Outbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
