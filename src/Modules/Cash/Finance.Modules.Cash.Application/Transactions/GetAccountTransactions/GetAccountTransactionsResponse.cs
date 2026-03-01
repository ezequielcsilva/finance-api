namespace Finance.Modules.Cash.Application.Transactions.GetAccountTransactions;

public sealed record GetAccountTransactionsResponse(
    IReadOnlyList<TransactionItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize);

public sealed record TransactionItemDto(
    Guid Id,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId,
    Guid? TransferGroupId,
    string? TransferKind,
    string? Notes,
    IReadOnlyList<Guid> TagIds);
