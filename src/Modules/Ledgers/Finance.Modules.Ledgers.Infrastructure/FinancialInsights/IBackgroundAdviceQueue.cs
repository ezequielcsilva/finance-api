using Finance.Modules.Ledgers.Application.FinancialInsights;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

public interface IBackgroundAdviceQueue
{
    ValueTask EnqueueAsync(AdviceQueueItem item, CancellationToken cancellationToken = default);

    ValueTask<AdviceQueueItem> ReadAsync(CancellationToken cancellationToken = default);
}
