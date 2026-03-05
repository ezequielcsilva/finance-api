namespace Finance.Modules.Cash.Application.Transactions.GetTransaction;

public sealed record TransactionDetailDto(
    Guid Id,
    Guid AccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId,
    Guid? TransferGroupId,
    string? TransferKind,
    string? Notes,
    IReadOnlyList<Guid> TagIds);
