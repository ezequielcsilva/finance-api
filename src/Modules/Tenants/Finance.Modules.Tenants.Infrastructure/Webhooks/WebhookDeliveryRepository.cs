using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class WebhookDeliveryRepository(TenancyDbContext dbContext) : IWebhookDeliveryRepository
{
    public async Task AddAsync(WebhookDelivery delivery, CancellationToken cancellationToken = default)
    {
        await dbContext.WebhookDeliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<WebhookDelivery>> GetPendingAsync(int limit, CancellationToken cancellationToken = default)
    {
        DateTime now = DateTime.UtcNow;
        return await dbContext.WebhookDeliveries
            .IgnoreQueryFilters()
            .Include(d => d.Subscription)
            .Where(d => d.Status == WebhookDeliveryStatus.Pending &&
                d.Subscription != null &&
                d.Subscription.IsActive &&
                (d.NextRetryAtUtc == null || d.NextRetryAtUtc <= now))
            .OrderBy(d => d.NextRetryAtUtc ?? d.CreatedAtUtc)
            .Take(limit)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<WebhookDelivery>> GetBySubscriptionIdAsync(Guid tenantId, Guid subscriptionId, int limit, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookDeliveries
            .Where(d => d.TenantId == tenantId && d.SubscriptionId == subscriptionId)
            .OrderByDescending(d => d.CreatedAtUtc)
            .Take(limit)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}
