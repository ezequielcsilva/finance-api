namespace Finance.Common.Application.EventLog;

public interface IEventLogQuery
{
    Task<IReadOnlyList<EventLogEntry>> GetRecentAsync(
        Guid tenantId,
        int limit,
        string? eventTypePrefix = null,
        DateTimeOffset? sinceUtc = null,
        CancellationToken ct = default);
}
