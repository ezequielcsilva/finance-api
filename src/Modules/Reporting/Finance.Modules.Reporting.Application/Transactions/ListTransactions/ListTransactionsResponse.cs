namespace Finance.Modules.Reporting.Application.Transactions.ListTransactions;

public sealed record ListTransactionsResponse(
    IReadOnlyList<TransactionListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize);
