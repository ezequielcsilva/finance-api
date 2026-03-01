namespace Finance.Modules.Cash.Infrastructure.Inbox;

internal sealed class InboxOptions
{
    public const string SectionName = "Cash:Inbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
