using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

/// <summary>PJ (Business) ledgers são criados apenas via BusinessEntity. Não criamos ledger genérico no upgrade de plano.</summary>
internal sealed class SubscriptionPlanUpgradedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext) : IIntegrationEventHandler<SubscriptionPlanUpgradedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((SubscriptionPlanUpgradedIntegrationEvent)integrationEvent, cancellationToken);

    public Task Handle(SubscriptionPlanUpgradedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);
        return Task.CompletedTask;
    }
}
