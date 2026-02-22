using System.Text.Json;
using Finance.Common.Application.EventLog;
using Finance.Common.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Finance.Common.Infrastructure.EventLog;

internal sealed class EfCoreEventLogWriter : IEventLogWriter
{
    private readonly EventLogDbContext _dbContext;
    private readonly ILogger<EfCoreEventLogWriter> _logger;

    public EfCoreEventLogWriter(EventLogDbContext dbContext, ILogger<EfCoreEventLogWriter> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task AppendAsync(EventLogEntry entry, CancellationToken ct = default)
    {
        try
        {
            string dataJson = entry.Data is string s
                ? s
                : JsonSerializer.Serialize(entry.Data);

            var entity = new EventLogEntity
            {
                EventId = entry.EventId,
                TenantId = entry.TenantId,
                OccurredAtUtc = entry.OccurredAtUtc,
                EventType = entry.EventType,
                AggregateType = entry.AggregateType,
                AggregateId = entry.AggregateId,
                ActorUserId = entry.ActorUserId,
                Severity = entry.Severity,
                CorrelationId = entry.CorrelationId,
                Data = dataJson
            };

            await _dbContext.EventLog.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Event log append failed for {EventType} (tenant: {TenantId})", entry.EventType, entry.TenantId);
        }
    }
}
