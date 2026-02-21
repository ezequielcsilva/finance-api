using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.Bills;

internal sealed class BillRepository : IBillRepository
{
    private readonly LedgerDbContext _dbContext;

    public BillRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Bill bill, CancellationToken cancellationToken = default)
    {
        await _dbContext.Bills.AddAsync(bill, cancellationToken);
    }

    public async Task<IReadOnlyList<Bill>> GetByTenantAndLedgerAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Bills.Where(b => b.TenantId == tenantId);
        if (ledgerId.HasValue)
        {
            query = query.Where(b => b.LedgerId == ledgerId.Value);
        }
        return await query.OrderBy(b => b.DueDay).ToListAsync(cancellationToken);
    }
}
