using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Domain.Tenants;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Tenants.Application.DomainEvents;

internal sealed class TenantCreatedDomainEventHandler(IEventBus eventBus) : IDomainEventHandler<TenantCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((TenantCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(TenantCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new TenantCreatedIntegrationEvent(domainEvent.TenantId, domainEvent.Name),
            cancellationToken);
    }
}
