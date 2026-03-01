using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Domain.Webhooks;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Webhooks;

internal sealed class WebhookSubscriptionRepository(TenancyDbContext dbContext) : IWebhookSubscriptionRepository
{
    public async Task<WebhookSubscription?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookSubscriptions
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<WebhookSubscription>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookSubscriptions
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WebhookSubscription>> GetActiveByTenantAndEventAsync(Guid tenantId, string eventType, CancellationToken cancellationToken = default)
    {
        string normalized = eventType.Trim().ToLowerInvariant();
        return await dbContext.WebhookSubscriptions
            .Where(s => s.TenantId == tenantId && s.IsActive && s.Events.Contains(normalized))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default)
    {
        await dbContext.WebhookSubscriptions.AddAsync(subscription, cancellationToken);
    }
}
