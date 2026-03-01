using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.LedgerPeriods;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.LedgerPeriods;

internal sealed class LedgerPeriodRepository : ILedgerPeriodRepository
{
    private readonly CashDbContext _dbContext;

    public LedgerPeriodRepository(CashDbContext dbContext)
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
;
    }

    public async Task<bool> IsPeriodClosedAsync(
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        LedgerPeriod? period = await FindAsync(tenantId, ledgerId, year, month, cancellationToken);
        return period?.IsClosed ?? false;
    }

    public async Task AddAsync(LedgerPeriod period, CancellationToken cancellationToken = default)
    {
        await _dbContext.LedgerPeriods.AddAsync(period, cancellationToken);
    }
}
