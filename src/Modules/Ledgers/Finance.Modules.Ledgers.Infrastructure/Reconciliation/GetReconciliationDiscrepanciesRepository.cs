using Finance.Modules.Ledgers.Application.Reconciliation;
using Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

internal sealed class GetReconciliationDiscrepanciesRepository : IGetReconciliationDiscrepanciesRepository
{
    private readonly LedgerDbContext _dbContext;

    public GetReconciliationDiscrepanciesRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ReconciliationDiscrepancyDto>> GetAsync(
        Guid tenantId,
        ReconciliationDiscrepancyStatus? status,
        Guid? accountId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ReconciliationDiscrepancy> query = _dbContext.ReconciliationDiscrepancies
            .Where(r => r.TenantId == tenantId
                        && (!status.HasValue || r.Status == status.Value)
                        && (!accountId.HasValue || r.AccountId == accountId.Value))
            .OrderByDescending(r => r.DetectedAtUtc);

        return await query
            .Select(r => new ReconciliationDiscrepancyDto(
                r.Id,
                r.AccountId,
                (int)r.DiscrepancyType,
                r.Amount,
                r.OccurredDate,
                r.Description,
                r.DetectedAtUtc,
                (int)r.Status,
                r.TransactionIdsJson))
            .ToListAsync(cancellationToken)
            ;
    }
}
