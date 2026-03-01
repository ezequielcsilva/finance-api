using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.IntegrationEvents;

namespace Finance.Modules.Tenancy.Application.Tenants.CreateTenant;

internal sealed class TenantCreatedDomainEventHandler(
    IEventBus eventBus,
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository) : IDomainEventHandler<TenantCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((TenantCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(TenantCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(domainEvent.TenantId, cancellationToken);
        string planCode = PlanCodes.Free;
        if (subscription is not null)
        {
            Plan? plan = await planRepository.GetByIdAsync(subscription.PlanId, cancellationToken);
            planCode = plan?.Code ?? PlanCodes.Free;
        }

        await eventBus.PublishAsync(
            new TenantCreatedIntegrationEvent(domainEvent.TenantId, domainEvent.Name, planCode),
            cancellationToken);
    }
}
