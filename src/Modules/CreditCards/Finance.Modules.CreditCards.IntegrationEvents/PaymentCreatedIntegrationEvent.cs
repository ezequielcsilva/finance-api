using Finance.Common.Application.EventBus;

namespace Finance.Modules.CreditCards.IntegrationEvents;

public sealed record PaymentCreatedIntegrationEvent(
    Guid TenantId,
    Guid PaymentAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description,
    string? IdempotencyKey) : IntegrationEvent;
