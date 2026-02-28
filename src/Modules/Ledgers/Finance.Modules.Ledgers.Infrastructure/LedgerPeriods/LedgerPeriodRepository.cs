using Finance.Modules.Ledgers.Application.LedgerPeriods;
using Finance.Modules.Ledgers.Domain.LedgerPeriods;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.LedgerPeriods;

internal sealed class LedgerPeriodRepository : ILedgerPeriodRepository
{
    private readonly LedgerDbContext _dbContext;

    public LedgerPeriodRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<LedgerPeriod?> FindAsync(
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.LedgerPeriods
            .FirstOrDefaultAsync(
                p => p.TenantId == tenantId && p.LedgerId == ledgerId && p.Year == year && p.Month == month,
                cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> IsPeriodClosedAsync(
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        LedgerPeriod? period = await FindAsync(tenantId, ledgerId, year, month, cancellationToken).ConfigureAwait(false);
        return period?.IsClosed ?? false;
    }

    public async Task AddAsync(LedgerPeriod period, CancellationToken cancellationToken = default)
    {
        await _dbContext.LedgerPeriods.AddAsync(period, cancellationToken).ConfigureAwait(false);
    }
}
