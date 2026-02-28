using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.PlannedTransactions;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class PlannedTransactionScheduledDomainEventHandler(IEventBus eventBus)
    : IDomainEventHandler<PlannedTransactionScheduledDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((PlannedTransactionScheduledDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(PlannedTransactionScheduledDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new PlannedTransactionScheduledIntegrationEvent(
                domainEvent.TenantId,
                domainEvent.PlannedTransactionId,
                domainEvent.PlannedDate,
                domainEvent.Amount,
                domainEvent.Status),
            cancellationToken).ConfigureAwait(false);
    }
}
