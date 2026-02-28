using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Analytics.Domain;
using Finance.Modules.Analytics.Infrastructure.Database;
using Finance.Modules.Ledgers.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Analytics.Infrastructure.IntegrationEvents;

internal sealed class LedgerCreatedProjectionHandler(
    IScopedTenantContext scopedTenantContext,
    AnalyticsDbContext dbContext) : IIntegrationEventHandler<LedgerCreatedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((LedgerCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(LedgerCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        bool exists = await dbContext.LedgerBalanceSnapshots
            .AnyAsync(
                x => x.TenantId == integrationEvent.TenantId && x.LedgerId == integrationEvent.LedgerId,
                cancellationToken).ConfigureAwait(false);

        if (!exists)
        {
            var snapshot = LedgerBalanceSnapshot.Create(
                integrationEvent.TenantId,
                integrationEvent.LedgerId,
                integrationEvent.LedgerName,
                integrationEvent.LedgerType,
                0m);
            dbContext.LedgerBalanceSnapshots.Add(snapshot);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
