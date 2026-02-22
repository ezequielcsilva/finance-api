namespace Finance.Modules.Ledgers.Infrastructure.Inbox;

internal sealed class InboxOptions
{
    public const string SectionName = "Ledger:Inbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
