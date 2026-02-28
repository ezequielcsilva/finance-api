using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Ledgers;

internal sealed class LedgerRepository : ILedgerRepository
{
    private readonly LedgerDbContext _dbContext;

    public LedgerRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default)
    {
        await _dbContext.Ledgers.AddAsync(ledger, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Ledger?> FindByIdAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Id == ledgerId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Ledger?> GetFirstForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Ledger?> GetByTenantAndTypeAsync(Guid tenantId, LedgerType type, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Type == type, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Ledger>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .Where(l => l.TenantId == tenantId)
            .OrderBy(l => l.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public void Remove(Ledger ledger)
    {
        _dbContext.Ledgers.Remove(ledger);
    }
}
