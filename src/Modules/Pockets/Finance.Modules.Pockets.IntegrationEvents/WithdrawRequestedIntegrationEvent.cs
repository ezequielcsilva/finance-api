using Finance.Common.Application.EventBus;

namespace Finance.Modules.Pockets.IntegrationEvents;

public sealed record WithdrawRequestedIntegrationEvent(
    Guid TenantId,
    Guid PocketAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description,
    string? IdempotencyKey) : IntegrationEvent;
