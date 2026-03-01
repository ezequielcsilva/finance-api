using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.DepositPocket;

public sealed record DepositPocketCommand(
    Guid PocketId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description = null,
    string? IdempotencyKey = null,
    string? IdempotencyScope = null) : ICommand<DepositPocketResult>;

public sealed record DepositPocketResult(Guid RequestId);
