using Finance.Common.Infrastructure.Inbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Inbox;

[DisallowConcurrentExecution]
internal sealed class ProcessInboxJob(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<ProcessInboxJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Cash - Beginning to process inbox messages");

        await using AsyncServiceScope scope = serviceScopeFactory.CreateAsyncScope();
        ICashInboxProcessor processor = scope.ServiceProvider.GetRequiredService<ICashInboxProcessor>();
        int processed = await processor.ProcessPendingBatchAsync(context.CancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Cash - Completed processing inbox messages ({Count} processed)", processed);
        }
    }
}
