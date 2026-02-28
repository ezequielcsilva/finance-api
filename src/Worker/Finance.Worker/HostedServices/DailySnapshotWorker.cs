using System.Diagnostics;
using Finance.Common.Application.Clock;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finance.Worker.HostedServices;

/// <summary>
/// Placeholder worker for daily snapshots. Future implementation will persist CashDailySnapshot
/// using ledger transactions and PlannedTransactions for projections.
/// </summary>
public sealed class DailySnapshotWorker : BackgroundService
{
    private static readonly ActivitySource ActivitySource = new("Finance.Worker");
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<DailySnapshotWorker> _logger;

    public DailySnapshotWorker(IDateTimeProvider dateTimeProvider, ILogger<DailySnapshotWorker> logger)
    {
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (Activity? activity = ActivitySource.StartActivity("DailySnapshotWorker.cycle", ActivityKind.Internal))
            {
                activity?.SetTag("scheduled_at", _dateTimeProvider.UtcNow.ToString("O"));
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("DailySnapshotWorker running at: {Time}", _dateTimeProvider.UtcNow);
                }
            }

            await Task.Delay(TimeSpan.FromDays(1), stoppingToken).ConfigureAwait(false);
        }
    }
}
