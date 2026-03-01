using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Ledgers;

internal sealed class LedgerRepository : ILedgerRepository
{
    private readonly CashDbContext _dbContext;

    public LedgerRepository(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default)
    {
        await _dbContext.Ledgers.AddAsync(ledger, cancellationToken);
    }

    public async Task<Ledger?> FindByIdAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Id == ledgerId, cancellationToken)
;
    }

    public async Task<Ledger?> FindByBusinessEntityIdAsync(Guid tenantId, Guid businessEntityId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.BusinessEntityId == businessEntityId, cancellationToken)
;
    }

    public async Task<Ledger?> GetByTenantAndTypeAsync(Guid tenantId, LedgerType type, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Type == type, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Ledger>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Ledgers
            .Where(l => l.TenantId == tenantId)
            .OrderBy(l => l.Name)
            .ToListAsync(cancellationToken)
;
    }
}
