using Microsoft.Extensions.Hosting;

namespace Finance.Worker.HostedServices;

public sealed class DailySnapshotWorker : BackgroundService
{
    private readonly ILogger<DailySnapshotWorker> _logger;

    public DailySnapshotWorker(ILogger<DailySnapshotWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("DailySnapshotWorker running at: {Time}", DateTimeOffset.Now);

            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }
}
