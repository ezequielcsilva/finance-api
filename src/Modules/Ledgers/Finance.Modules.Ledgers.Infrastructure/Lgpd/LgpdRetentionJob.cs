using Finance.Common.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure.Lgpd;

[DisallowConcurrentExecution]
internal sealed class LgpdRetentionJob : IJob
{
    private readonly EventLogDbContext _eventLogDbContext;
    private readonly LgpdOptions _options;
    private readonly ILogger<LgpdRetentionJob> _logger;

    public LgpdRetentionJob(
        EventLogDbContext eventLogDbContext,
        IOptions<LgpdOptions> options,
        ILogger<LgpdRetentionJob> logger)
    {
        _eventLogDbContext = eventLogDbContext;
        _options = options.Value;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        int months = _options.EventLogRetentionMonths;
        if (months <= 0)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("LgpdRetentionJob skipped - EventLogRetentionMonths is {Months}", months);
            }
            return;
        }

        DateTimeOffset cutoff = DateTimeOffset.UtcNow.AddMonths(-months);
        int deleted = await _eventLogDbContext.EventLog
            .Where(e => e.OccurredAtUtc < cutoff)
            .ExecuteDeleteAsync(context.CancellationToken)
            .ConfigureAwait(false);

        if (deleted > 0 && _logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation(
                "LgpdRetentionJob completed - purged {Count} event_log entries older than {Cutoff:yyyy-MM-dd}",
                deleted,
                cutoff);
        }
    }
}
