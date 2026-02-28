using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Bills;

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

    public async Task<Bill?> FindByIdAsync(Guid tenantId, Guid billId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bills
            .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.Id == billId, cancellationToken)
;
    }

    public async Task<bool> ExistsByPaymentAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bills
            .AnyAsync(b => b.TenantId == tenantId && b.PaymentAccountId == accountId, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Bill>> GetByTenantAndLedgerAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default)
    {
        IQueryable<Bill> query = _dbContext.Bills.Where(b => b.TenantId == tenantId);
        if (ledgerId.HasValue)
        {
            query = query.Where(b => b.LedgerId == ledgerId.Value);
        }
        return await query.OrderBy(b => b.DueDay).ToListAsync(cancellationToken);
    }

    public void Remove(Bill bill)
    {
        _dbContext.Bills.Remove(bill);
    }
}
