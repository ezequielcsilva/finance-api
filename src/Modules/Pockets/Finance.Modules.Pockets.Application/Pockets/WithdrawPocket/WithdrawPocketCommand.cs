using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.WithdrawPocket;

public sealed record WithdrawPocketCommand(
    Guid PocketId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description = null,
    string? IdempotencyKey = null,
    string? IdempotencyScope = null) : ICommand<WithdrawPocketResult>;

public sealed record WithdrawPocketResult(Guid RequestId);
