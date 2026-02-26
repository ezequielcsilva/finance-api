using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class InstallmentPlanCreatedDomainEventHandler(IEventBus eventBus)
    : IDomainEventHandler<InstallmentPlanCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var integrationEvent = new InstallmentPlanCreatedIntegrationEvent(
            domainEvent.InstallmentPlan.TenantId,
            domainEvent.InstallmentPlan.Id);

        await eventBus.PublishAsync(integrationEvent, cancellationToken);
    }
}
