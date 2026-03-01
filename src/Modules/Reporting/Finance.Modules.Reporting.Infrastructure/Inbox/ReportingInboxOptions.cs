namespace Finance.Modules.Reporting.Infrastructure.Inbox;

internal sealed class ReportingInboxOptions
{
    public const string SectionName = "Reporting:Inbox";

    public int IntervalInSeconds { get; init; } = 5;

    public int BatchSize { get; init; } = 20;
}
