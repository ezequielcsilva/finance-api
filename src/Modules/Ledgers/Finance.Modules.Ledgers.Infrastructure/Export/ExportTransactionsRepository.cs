using Finance.Modules.Ledgers.Application.Export;
using Finance.Modules.Ledgers.Application.Export.GetExportTransactions;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Export;

internal sealed class ExportTransactionsRepository : IGetExportTransactionsRepository
{
    private readonly LedgerDbContext _dbContext;

    public ExportTransactionsRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ExportTransactionDto>> GetForExportAsync(
        Guid tenantId,
        DateOnly from,
        DateOnly to,
        Guid? accountId,
        Guid? ledgerId,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var rows = await (from t in _dbContext.Transactions
            join a in _dbContext.Accounts on t.AccountId equals a.Id
            join c in _dbContext.Categories on t.CategoryId equals c.Id into cat
            from c in cat.DefaultIfEmpty()
            join cc in _dbContext.CostCenters on t.CostCenterId equals cc.Id into costCenter
            from cc in costCenter.DefaultIfEmpty()
            where t.TenantId == tenantId
                  && t.OccurredAtUtc >= fromUtc
                  && t.OccurredAtUtc <= toUtc
                  && (!accountId.HasValue || t.AccountId == accountId.Value)
                  && (!ledgerId.HasValue || a.LedgerId == ledgerId.Value)
            orderby t.OccurredAtUtc ascending
            select new
            {
                t.Id,
                t.OccurredAtUtc,
                AccountName = a.Name,
                AccountNumber = a.AccountNumber,
                t.Amount,
                t.Description,
                CategoryName = c != null ? c.Name : null,
                CategoryGroup = c != null ? c.Group : null,
                CostCenterName = cc != null ? cc.Name : null,
                CostCenterCode = cc != null ? cc.Code : null,
                t.Tags
            }).ToListAsync(cancellationToken).ConfigureAwait(false);

        return rows.Select(r => new ExportTransactionDto(
            r.Id,
            r.OccurredAtUtc,
            r.AccountName,
            r.AccountNumber,
            r.Amount,
            r.Description,
            r.CategoryName,
            r.CategoryGroup,
            r.CostCenterName,
            r.CostCenterCode,
            r.Tags)).ToList();
    }
}
