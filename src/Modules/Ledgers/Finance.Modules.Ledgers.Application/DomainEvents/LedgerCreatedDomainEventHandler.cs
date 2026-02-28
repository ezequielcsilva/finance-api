using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class LedgerCreatedDomainEventHandler(IEventBus eventBus) : IDomainEventHandler<LedgerCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((LedgerCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(LedgerCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new LedgerCreatedIntegrationEvent(domainEvent.TenantId, domainEvent.LedgerId, domainEvent.Name, (int)domainEvent.Type),
            cancellationToken).ConfigureAwait(false);
    }
}
