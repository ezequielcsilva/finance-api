using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class LedgerCreatedDomainEventHandler(IEventBus eventBus) : IDomainEventHandler<LedgerCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((LedgerCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(LedgerCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Ledger ledger = domainEvent.Ledger;
        await eventBus.PublishAsync(
            new LedgerCreatedIntegrationEvent(ledger.TenantId, ledger.Id, ledger.Name, (int)ledger.Type),
            cancellationToken);
    }
}
