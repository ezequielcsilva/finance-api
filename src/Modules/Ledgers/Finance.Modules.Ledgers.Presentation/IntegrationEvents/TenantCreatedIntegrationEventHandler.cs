using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.IntegrationEvents;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Ledgers.Presentation.IntegrationEvents;

internal sealed class TenantCreatedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ILedgerRepository ledgerRepository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus) : IIntegrationEventHandler<TenantCreatedIntegrationEvent>
{
    private const int PlanFree = 0;

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((TenantCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(TenantCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        // PF (Personal) - sempre criado para todos os planos
        const string personalLedgerName = "Personal";
        Ledger? existingPf = await ledgerRepository.GetByTenantAndTypeAsync(integrationEvent.TenantId, LedgerType.PF, cancellationToken).ConfigureAwait(false);
        if (existingPf is null)
        {
            var pfLedger = Ledger.Create(integrationEvent.TenantId, LedgerType.PF, personalLedgerName);
            await ledgerRepository.AddAsync(pfLedger, cancellationToken).ConfigureAwait(false);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await eventBus.PublishAsync(new LedgerCreatedIntegrationEvent(integrationEvent.TenantId, pfLedger.Id, personalLedgerName, (int)LedgerType.PF), cancellationToken).ConfigureAwait(false);
        }

        // PJ (Business) - apenas para planos pagos (Pro, Business)
        if (integrationEvent.Plan == PlanFree)
        {
            return;
        }

        const string businessLedgerName = "Business";
        Ledger? existingPj = await ledgerRepository.GetByTenantAndTypeAsync(integrationEvent.TenantId, LedgerType.PJ, cancellationToken).ConfigureAwait(false);
        if (existingPj is null)
        {
            var pjLedger = Ledger.Create(integrationEvent.TenantId, LedgerType.PJ, businessLedgerName);
            await ledgerRepository.AddAsync(pjLedger, cancellationToken).ConfigureAwait(false);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await eventBus.PublishAsync(new LedgerCreatedIntegrationEvent(integrationEvent.TenantId, pjLedger.Id, businessLedgerName, (int)LedgerType.PJ), cancellationToken).ConfigureAwait(false);
        }
    }
}
