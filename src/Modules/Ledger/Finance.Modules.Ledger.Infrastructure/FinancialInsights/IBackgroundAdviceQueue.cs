using Finance.Modules.Ledger.Application.FinancialInsights;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

public interface IBackgroundAdviceQueue
{
    ValueTask EnqueueAsync(AdviceQueueItem item, CancellationToken cancellationToken = default);

    ValueTask<AdviceQueueItem> ReadAsync(CancellationToken cancellationToken = default);
}
