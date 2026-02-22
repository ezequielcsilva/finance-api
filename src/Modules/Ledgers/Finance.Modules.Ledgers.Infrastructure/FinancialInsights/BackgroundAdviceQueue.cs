using System.Threading.Channels;
using Finance.Modules.Ledgers.Application.FinancialInsights;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class BackgroundAdviceQueue : IBackgroundAdviceQueue
{
    private readonly Channel<AdviceQueueItem> _channel = Channel.CreateBounded<AdviceQueueItem>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.DropOldest
    });

    public ValueTask EnqueueAsync(AdviceQueueItem item, CancellationToken cancellationToken = default) =>
        _channel.Writer.WriteAsync(item, cancellationToken);

    public ValueTask<AdviceQueueItem> ReadAsync(CancellationToken cancellationToken = default) =>
        _channel.Reader.ReadAsync(cancellationToken);
}
