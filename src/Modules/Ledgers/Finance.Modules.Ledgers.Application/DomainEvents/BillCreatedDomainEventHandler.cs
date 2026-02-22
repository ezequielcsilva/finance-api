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
            domainEvent.Bill.TenantId,
            domainEvent.Bill.Id,
            domainEvent.Bill.LedgerId,
            domainEvent.Bill.Amount,
            domainEvent.Bill.DueDay,
            domainEvent.Bill.Frequency.ToString());

        await eventBus.PublishAsync(integrationEvent, cancellationToken);
    }
}
