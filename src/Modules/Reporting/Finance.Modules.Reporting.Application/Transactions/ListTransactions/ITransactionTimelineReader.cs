namespace Finance.Modules.Reporting.Application.Transactions.ListTransactions;

public interface ITransactionTimelineReader
{
    Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount)> GetTimelineAsync(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        string? type,
        Guid? categoryId,
        int page,
        int pageSize,
        bool includePlanned,
        CancellationToken cancellationToken = default);
}
