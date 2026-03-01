using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.Tenancy.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

internal sealed class TenantCreatedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ILedgerRepository ledgerRepository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus) : IIntegrationEventHandler<TenantCreatedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((TenantCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(TenantCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        const string personalLedgerName = "Personal";
        Ledger? existingPf = await ledgerRepository.GetByTenantAndTypeAsync(integrationEvent.TenantId, LedgerType.Personal, cancellationToken);
        if (existingPf is null)
        {
            var pfLedger = Ledger.CreatePersonal(integrationEvent.TenantId, personalLedgerName);
            await ledgerRepository.AddAsync(pfLedger, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new LedgerCreatedIntegrationEvent(integrationEvent.TenantId, pfLedger.Id, personalLedgerName, (int)LedgerType.Personal), cancellationToken);
        }

        // PJ (Business) ledgers são criados apenas via BusinessEntity (POST /tenancy/business-entities).
    }
}
