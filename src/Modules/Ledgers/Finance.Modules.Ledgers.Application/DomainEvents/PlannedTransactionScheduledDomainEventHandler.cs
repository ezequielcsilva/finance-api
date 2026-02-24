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
        var pt = domainEvent.PlannedTransaction;
        await eventBus.PublishAsync(
            new PlannedTransactionScheduledIntegrationEvent(
                pt.TenantId,
                pt.Id,
                pt.PlannedDate,
                pt.Amount,
                pt.Status),
            cancellationToken);
    }
}
