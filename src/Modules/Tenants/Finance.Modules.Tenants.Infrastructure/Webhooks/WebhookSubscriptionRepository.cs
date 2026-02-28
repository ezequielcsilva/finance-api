using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class WebhookSubscriptionRepository(TenancyDbContext dbContext) : IWebhookSubscriptionRepository
{
    public async Task<WebhookSubscription?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookSubscriptions
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == id, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<WebhookSubscription>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookSubscriptions
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.CreatedAtUtc)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<WebhookSubscription>> GetActiveByTenantAndEventAsync(Guid tenantId, string eventType, CancellationToken cancellationToken = default)
    {
        string normalized = eventType.Trim().ToLowerInvariant();
        return await dbContext.WebhookSubscriptions
            .Where(s => s.TenantId == tenantId && s.IsActive && s.Events.Contains(normalized))
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default)
    {
        await dbContext.WebhookSubscriptions.AddAsync(subscription, cancellationToken).ConfigureAwait(false);
    }
}
