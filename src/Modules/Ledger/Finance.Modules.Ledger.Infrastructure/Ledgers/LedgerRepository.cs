using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.Ledgers;

internal sealed class LedgerRepository : ILedgerRepository
{
    private readonly LedgerDbContext _dbContext;

    public LedgerRepository(LedgerDbContext dbContext)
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
            .FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Id == ledgerId, cancellationToken);
    }
}
