using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Domain.Tenants;
using Finance.Modules.Tenants.IntegrationEvents;
using Finance.Modules.Tenants.Application.Subscriptions;

namespace Finance.Modules.Tenants.Application.DomainEvents;

internal sealed class TenantCreatedDomainEventHandler(
    IEventBus eventBus,
    ISubscriptionRepository subscriptionRepository) : IDomainEventHandler<TenantCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((TenantCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(TenantCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(domainEvent.TenantId, cancellationToken).ConfigureAwait(false);
        int plan = (int)(subscription?.Plan ?? Plan.Free);

        await eventBus.PublishAsync(
            new TenantCreatedIntegrationEvent(domainEvent.TenantId, domainEvent.Name, plan),
            cancellationToken).ConfigureAwait(false);
    }
}
