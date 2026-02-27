using System.Diagnostics;

namespace Finance.Common.Infrastructure.Outbox;

/// <summary>
/// ActivitySource for outbox jobs. Enables spans for ProcessOutboxJob/ProcessTenancyOutboxJob
/// when registered via AddSource("Finance.OutboxJobs").
/// </summary>
internal static class OutboxTracePropagation
{
    public static readonly ActivitySource ActivitySource = new("Finance.OutboxJobs");

    /// <summary>
    /// Tries to parse W3C trace context and returns an ActivityContext for propagation.
    /// Returns null when traceParent is null/empty or parsing fails (e.g. legacy outbox rows).
    /// </summary>
    public static ActivityContext? TryParseContext(string? traceParent, string? traceState)
    {
        if (string.IsNullOrWhiteSpace(traceParent))
        {
            return null;
        }

        return ActivityContext.TryParse(traceParent, traceState, out ActivityContext ctx)
            ? ctx
            : null;
    }
}
