using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Transactions.CreateTransaction;

public sealed record CreateTransactionCommand(
    Guid AccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId = null,
    string? Notes = null,
    IReadOnlyList<Guid>? TagIds = null) : ICommand<Guid>;
