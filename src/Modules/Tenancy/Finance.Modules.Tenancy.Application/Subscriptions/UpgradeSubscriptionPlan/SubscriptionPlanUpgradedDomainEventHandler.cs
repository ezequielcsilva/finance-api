using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.IntegrationEvents;

namespace Finance.Modules.Tenancy.Application.Subscriptions.UpgradeSubscriptionPlan;

internal sealed class SubscriptionPlanUpgradedDomainEventHandler(
    IEventBus eventBus,
    IPlanRepository planRepository) : IDomainEventHandler<SubscriptionPlanUpgradedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((SubscriptionPlanUpgradedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(SubscriptionPlanUpgradedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Plan? plan = await planRepository.GetByIdAsync(domainEvent.NewPlanId, cancellationToken);
        string planCode = plan?.Code ?? "FREE";
        await eventBus.PublishAsync(
            new SubscriptionPlanUpgradedIntegrationEvent(domainEvent.TenantId, planCode),
            cancellationToken);
    }
}
