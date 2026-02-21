using Finance.Modules.Ledger.Application.FinancialInsights;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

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
                using var scope = _serviceProvider.CreateScope();
                var queue = scope.ServiceProvider.GetRequiredService<IBackgroundAdviceQueue>();
                var adviceService = scope.ServiceProvider.GetRequiredService<IAiAdviceService>();

                var item = await queue.ReadAsync(stoppingToken);

                await adviceService.GenerateAdviceAsync(
                    item.TenantId,
                    item.Trigger,
                    item.Snapshot,
                    stoppingToken);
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
