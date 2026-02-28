using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Domain.Subscriptions;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Tenants.Application.DomainEvents;

internal sealed class SubscriptionPlanUpgradedDomainEventHandler(IEventBus eventBus)
    : IDomainEventHandler<SubscriptionPlanUpgradedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((SubscriptionPlanUpgradedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(SubscriptionPlanUpgradedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new SubscriptionPlanUpgradedIntegrationEvent(domainEvent.TenantId, (int)domainEvent.NewPlan),
            cancellationToken).ConfigureAwait(false);
    }
}
