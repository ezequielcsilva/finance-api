using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.Goals.ReserveTransfers;

public sealed record CreateGoalReserveTransferCommand(
    Guid GoalId,
    Guid FromAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description) : ICommand<CreateGoalReserveTransferResponse>;
