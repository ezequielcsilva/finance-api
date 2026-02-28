using System.Threading.Channels;
using Finance.Modules.Ledgers.Application.Imports;

namespace Finance.Modules.Ledgers.Infrastructure.Imports;

internal sealed class BackgroundImportQueue : IBackgroundImportQueue
{
    private readonly Channel<ImportQueueItem> _channel = Channel.CreateBounded<ImportQueueItem>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.Wait
    });

    private long _count;

    public int Count => (int)Math.Max(0, Interlocked.Read(ref _count));

    public ValueTask EnqueueAsync(ImportQueueItem item, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _count);
        return _channel.Writer.WriteAsync(item, cancellationToken);
    }

    public async ValueTask<ImportQueueItem> ReadAsync(CancellationToken cancellationToken = default)
    {
        ImportQueueItem item = await _channel.Reader.ReadAsync(cancellationToken).ConfigureAwait(false);
        Interlocked.Decrement(ref _count);
        return item;
    }
}
