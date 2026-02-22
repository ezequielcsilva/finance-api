using System.Text.Json;
using Finance.Common.Application.EventLog;
using Finance.Common.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Common.Infrastructure.EventLog;

internal sealed class EfCoreEventLogQuery : IEventLogQuery
{
    private readonly EventLogDbContext _dbContext;

    public EfCoreEventLogQuery(EventLogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<EventLogEntry>> GetRecentAsync(
        Guid tenantId,
        int limit,
        string? eventTypePrefix = null,
        DateTimeOffset? sinceUtc = null,
        CancellationToken ct = default)
    {
        IQueryable<EventLogEntity> query = _dbContext.EventLog
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId);

        if (!string.IsNullOrEmpty(eventTypePrefix))
        {
            query = query.Where(e => e.EventType.StartsWith(eventTypePrefix));
        }

        if (sinceUtc.HasValue)
        {
            query = query.Where(e => e.OccurredAtUtc >= sinceUtc.Value);
        }

        List<EventLogEntity> entities = await query
            .OrderByDescending(e => e.OccurredAtUtc)
            .Take(limit)
            .ToListAsync(ct);

        return entities.Select(Map).ToList();
    }

    private static EventLogEntry Map(EventLogEntity e)
    {
        using var doc = JsonDocument.Parse(e.Data);
        object data = doc.RootElement.Clone();
        return new EventLogEntry
        {
            EventId = e.EventId,
            TenantId = e.TenantId,
            OccurredAtUtc = e.OccurredAtUtc,
            EventType = e.EventType,
            AggregateType = e.AggregateType,
            AggregateId = e.AggregateId,
            ActorUserId = e.ActorUserId,
            Severity = e.Severity,
            CorrelationId = e.CorrelationId,
            Data = data
        };
    }
}
