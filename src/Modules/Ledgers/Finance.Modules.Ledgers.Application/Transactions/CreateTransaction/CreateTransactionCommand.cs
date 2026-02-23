using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

public sealed record CreateTransactionCommand(
    Guid AccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId = null,
    Guid? CostCenterId = null,
    string? Tags = null) : ICommand<Guid>;
