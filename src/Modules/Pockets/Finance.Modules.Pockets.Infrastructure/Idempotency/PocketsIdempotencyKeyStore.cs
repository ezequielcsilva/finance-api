using Finance.Common.Application.Tenancy;
using Finance.Modules.Pockets.Application.Pockets;
using Finance.Modules.Pockets.Domain.Idempotency;
using Finance.Modules.Pockets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Pockets.Infrastructure.Idempotency;

internal sealed class PocketsIdempotencyKeyStore : IIdempotencyKeyStore
{
    private readonly PocketsDbContext _db;
    private readonly ICurrentTenant _currentTenant;

    public PocketsIdempotencyKeyStore(PocketsDbContext db, ICurrentTenant currentTenant)
    {
        _db = db;
        _currentTenant = currentTenant;
    }

    public async Task<string?> GetCachedResponseJsonAsync(string key, string scope, CancellationToken cancellationToken = default)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IdempotencyKey? existing = await _db.IdempotencyKeys
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.Key == key && x.Scope == scope)
            .FirstOrDefaultAsync(cancellationToken)
;

        return existing?.ResponseJson;
    }

    public void PrepareAdd(string key, string scope, string responseJson)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        _db.IdempotencyKeys.Add(new IdempotencyKey
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Key = key,
            Scope = scope,
            ResponseJson = responseJson,
            CreatedAtUtc = DateTime.UtcNow
        });
    }
}
