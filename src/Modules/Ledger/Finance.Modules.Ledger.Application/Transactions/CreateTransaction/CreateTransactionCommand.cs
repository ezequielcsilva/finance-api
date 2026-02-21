using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Transactions.CreateTransaction;

public sealed record CreateTransactionCommand(
    Guid AccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId = null) : ICommand<Guid>;
