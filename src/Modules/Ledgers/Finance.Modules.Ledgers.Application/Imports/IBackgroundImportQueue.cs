namespace Finance.Modules.Ledgers.Application.Imports;

public interface IBackgroundImportQueue
{
    ValueTask EnqueueAsync(ImportQueueItem item, CancellationToken cancellationToken = default);

    ValueTask<ImportQueueItem> ReadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Aproximação do número de itens na fila (para observabilidade).
    /// </summary>
    int Count { get; }
}
