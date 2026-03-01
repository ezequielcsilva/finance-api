using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Reporting.Domain;
using Finance.Modules.Reporting.Infrastructure.Database;
using Finance.Modules.Cash.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Reporting.Infrastructure.IntegrationEvents;

internal sealed class TransactionCreatedProjectionHandler(
    IScopedTenantContext scopedTenantContext,
    ReportingDbContext dbContext) : IIntegrationEventHandler<TransactionCreatedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((TransactionCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(TransactionCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        LedgerBalanceSnapshot? snapshot = await dbContext.LedgerBalanceSnapshots
            .FirstOrDefaultAsync(
                x => x.TenantId == integrationEvent.TenantId && x.LedgerId == integrationEvent.LedgerId,
                cancellationToken);

        if (snapshot is not null)
        {
            snapshot.AddBalance(integrationEvent.Amount);
        }
        else
        {
            var newSnapshot = LedgerBalanceSnapshot.Create(
                integrationEvent.TenantId,
                integrationEvent.LedgerId,
                integrationEvent.LedgerName,
                integrationEvent.LedgerType,
                integrationEvent.Amount);
            dbContext.LedgerBalanceSnapshots.Add(newSnapshot);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
