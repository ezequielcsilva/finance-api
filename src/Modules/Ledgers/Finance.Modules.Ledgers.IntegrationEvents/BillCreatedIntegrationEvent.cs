using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record BillCreatedIntegrationEvent(
    Guid TenantId,
    Guid BillId,
    Guid LedgerId,
    decimal Amount,
    int DueDay,
    string Frequency) : IntegrationEvent;
