using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Transfers.CreateTransferPjToPf;

public sealed record CreateTransferPjToPfCommand(
    Guid PjAccountId,
    Guid PfAccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    string TransferKind,
    Guid? CategoryId = null) : ICommand<Guid>;
