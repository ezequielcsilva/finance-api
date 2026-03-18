namespace Finance.Modules.Reporting.Application.Transactions.ListTransactions;

public sealed record TransactionListItemDto(
    string Type,
    Guid? Id,
    DateTime OccurredAtUtc,
    decimal Amount,
    string Description,
    Guid? AccountId,
    Guid? CreditCardId,
    Guid? SourceRecurringRuleId,
    Guid? CategoryId,
    string? Notes,
    IReadOnlyList<Guid> TagIds,
    Guid? TransferGroupId,
    string? TransferKind);
