using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Analytics.Domain;
using Finance.Modules.Analytics.Infrastructure.Database;
using Finance.Modules.Ledgers.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Analytics.Infrastructure.IntegrationEvents;

internal sealed class PlannedTransactionScheduledProjectionHandler(
    IScopedTenantContext scopedTenantContext,
    AnalyticsDbContext dbContext) : IIntegrationEventHandler<PlannedTransactionScheduledIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((PlannedTransactionScheduledIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(PlannedTransactionScheduledIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        bool exists = await dbContext.ObligationSnapshots
            .AnyAsync(
                x => x.PlannedTransactionId == integrationEvent.PlannedTransactionId,
                cancellationToken);

        if (!exists)
        {
            var snapshot = ObligationSnapshot.Create(
                integrationEvent.TenantId,
                integrationEvent.PlannedTransactionId,
                integrationEvent.PlannedDate,
                integrationEvent.Amount,
                integrationEvent.Status);
            dbContext.ObligationSnapshots.Add(snapshot);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
