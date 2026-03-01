using Finance.Modules.Tenancy.Application.Billing;
using Finance.Modules.Tenancy.Domain.Billing;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

internal sealed class BillingWebhookEventRepository : IBillingWebhookEventRepository
{
    private readonly TenancyDbContext _dbContext;

    public BillingWebhookEventRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> TryMarkProcessedAsync(string providerKey, string externalEventId, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.BillingWebhookEvents
            .AnyAsync(e => e.ProviderKey == providerKey && e.ExternalEventId == externalEventId, cancellationToken)
;

        if (exists)
        {
            return false;
        }

        _dbContext.BillingWebhookEvents.Add(new BillingWebhookEvent
        {
            Id = Guid.NewGuid(),
            ProviderKey = providerKey,
            ExternalEventId = externalEventId,
            ProcessedAtUtc = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
