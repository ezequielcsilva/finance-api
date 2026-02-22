using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.IntegrationEvents;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Ledgers.Presentation.IntegrationEvents;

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

        const string defaultLedgerName = "Principal";
        Ledger? existing = await ledgerRepository.GetFirstForTenantAsync(integrationEvent.TenantId, cancellationToken);
        if (existing is not null)
        {
            return; // Idempotent: ledger already created for this tenant
        }

        var ledger = Ledger.Create(integrationEvent.TenantId, LedgerType.PF, defaultLedgerName);
        await ledgerRepository.AddAsync(ledger, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await eventBus.PublishAsync(new LedgerCreatedIntegrationEvent(integrationEvent.TenantId, ledger.Id, defaultLedgerName), cancellationToken);
    }
}
