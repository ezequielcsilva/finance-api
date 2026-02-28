using Finance.Modules.Ledgers.Application.FinancialInsights;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class AiAdviceBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AiAdviceBackgroundService> _logger;

    public AiAdviceBackgroundService(IServiceProvider serviceProvider, ILogger<AiAdviceBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AI Advice background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using IServiceScope scope = _serviceProvider.CreateScope();
                IBackgroundAdviceQueue queue = scope.ServiceProvider.GetRequiredService<IBackgroundAdviceQueue>();
                IAiAdviceService adviceService = scope.ServiceProvider.GetRequiredService<IAiAdviceService>();

                AdviceQueueItem item = await queue.ReadAsync(stoppingToken).ConfigureAwait(false);

                await adviceService.GenerateAdviceAsync(
                    item.TenantId,
                    item.Trigger,
                    item.Snapshot,
                    stoppingToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing AI advice queue item");
            }
        }

        _logger.LogInformation("AI Advice background service stopped");
    }
}
