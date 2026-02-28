using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class BillCreatedDomainEventHandler(IEventBus eventBus) : IDomainEventHandler<BillCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((BillCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(BillCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var integrationEvent = new BillCreatedIntegrationEvent(
            domainEvent.TenantId,
            domainEvent.BillId,
            domainEvent.LedgerId,
            domainEvent.Amount,
            domainEvent.DueDay,
            domainEvent.Frequency);

        await eventBus.PublishAsync(integrationEvent, cancellationToken);
    }
}
