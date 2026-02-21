using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Transfers.CreateTransferPjToPf;

public sealed record CreateTransferPjToPfCommand(
    Guid PjAccountId,
    Guid PfAccountId,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    string TransferKind) : ICommand<Guid>;
