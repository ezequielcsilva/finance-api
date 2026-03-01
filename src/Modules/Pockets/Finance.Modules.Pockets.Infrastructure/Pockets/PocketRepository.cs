using Finance.Common.Application.Tenancy;
using Finance.Modules.Pockets.Application.Pockets;
using Finance.Modules.Pockets.Domain.Pockets;
using Finance.Modules.Pockets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Pockets.Infrastructure.Pockets;

internal sealed class PocketRepository : IPocketRepository
{
    private readonly PocketsDbContext _db;

    public PocketRepository(PocketsDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Pocket pocket, CancellationToken cancellationToken = default)
    {
        await _db.Pockets.AddAsync(pocket, cancellationToken);
    }

    public async Task<Pocket?> FindByIdAsync(Guid tenantId, Guid pocketId, CancellationToken cancellationToken = default)
    {
        return await _db.Pockets
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == pocketId, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Pocket>> GetByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _db.Pockets
            .Where(p => p.TenantId == tenantId && p.LedgerId == ledgerId && !p.IsArchived)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken)
;
    }

    public async Task<IReadOnlyList<Pocket>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _db.Pockets
            .Where(p => p.TenantId == tenantId && !p.IsArchived)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken)
;
    }

    public void Remove(Pocket pocket)
    {
        _db.Pockets.Remove(pocket);
    }
}
