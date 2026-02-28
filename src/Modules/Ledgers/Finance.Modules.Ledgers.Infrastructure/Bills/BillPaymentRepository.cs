using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Bills;

internal sealed class BillPaymentRepository : IBillPaymentRepository
{
    private readonly LedgerDbContext _dbContext;

    public BillPaymentRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(BillPayment billPayment, CancellationToken cancellationToken = default)
    {
        await _dbContext.BillPayments.AddAsync(billPayment, cancellationToken).ConfigureAwait(false);
    }

    public async Task<BillPayment?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BillPayments
            .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> ExistsForBillAndDateAsync(Guid tenantId, Guid billId, DateOnly plannedDate, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BillPayments
            .AnyAsync(b => b.TenantId == tenantId && b.BillId == billId && b.PlannedDate == plannedDate, cancellationToken)
            .ConfigureAwait(false);
    }
}
