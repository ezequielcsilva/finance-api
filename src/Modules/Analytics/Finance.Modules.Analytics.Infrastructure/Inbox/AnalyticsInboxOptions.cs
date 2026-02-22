namespace Finance.Modules.Analytics.Infrastructure.Inbox;

internal sealed class AnalyticsInboxOptions
{
    public const string SectionName = "Analytics:Inbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
