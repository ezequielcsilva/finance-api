using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.IntegrationEvents;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Ledgers.Presentation.IntegrationEvents;

internal sealed class SubscriptionPlanUpgradedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ILedgerRepository ledgerRepository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus) : IIntegrationEventHandler<SubscriptionPlanUpgradedIntegrationEvent>
{
    private const int PlanFree = 0;
    private const string businessLedgerName = "Business";

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((SubscriptionPlanUpgradedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(SubscriptionPlanUpgradedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent.Plan == PlanFree)
        {
            return;
        }

        scopedTenantContext.Set(integrationEvent.TenantId);

        Ledger? existingPj = await ledgerRepository.GetByTenantAndTypeAsync(integrationEvent.TenantId, LedgerType.PJ, cancellationToken).ConfigureAwait(false);
        if (existingPj is not null)
        {
            return;
        }

        var pjLedger = Ledger.Create(integrationEvent.TenantId, LedgerType.PJ, businessLedgerName);
        await ledgerRepository.AddAsync(pjLedger, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await eventBus.PublishAsync(new LedgerCreatedIntegrationEvent(integrationEvent.TenantId, pjLedger.Id, businessLedgerName, (int)LedgerType.PJ), cancellationToken).ConfigureAwait(false);
    }
}
