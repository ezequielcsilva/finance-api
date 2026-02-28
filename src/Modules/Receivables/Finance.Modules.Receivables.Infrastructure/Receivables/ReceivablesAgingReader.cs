using Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;
using Finance.Modules.Receivables.Domain.Receivables;
using Finance.Modules.Receivables.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Receivables.Infrastructure.Receivables;

internal sealed class ReceivablesAgingReader : IReceivablesAgingReader
{
    private readonly ReceivablesDbContext _dbContext;

    public ReceivablesAgingReader(ReceivablesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ReceivablesAgingResponse> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        DateOnly asOf,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Receivable> query = _dbContext.Receivables
            .Where(r => r.TenantId == tenantId)
            .Where(r => r.Status == ReceivableStatus.Open || r.Status == ReceivableStatus.Overdue)
            .Where(r => r.Amount > r.PaidAmount);

        if (ledgerId.HasValue)
        {
            query = query.Where(r => r.LedgerId == ledgerId.Value);
        }

        List<Receivable> receivables = await query.ToListAsync(cancellationToken).ConfigureAwait(false);

        decimal bucket0To30 = 0m;
        decimal bucket31To60 = 0m;
        decimal bucket61To90 = 0m;
        decimal bucketOver90 = 0m;

        foreach (Receivable r in receivables)
        {
            decimal remaining = r.Amount - r.PaidAmount;
            int daysOverdue = (asOf.ToDateTime(TimeOnly.MinValue) - r.DueDate.ToDateTime(TimeOnly.MinValue)).Days;

            if (daysOverdue <= 30)
            {
                bucket0To30 += remaining;
            }
            else if (daysOverdue <= 60)
            {
                bucket31To60 += remaining;
            }
            else if (daysOverdue <= 90)
            {
                bucket61To90 += remaining;
            }
            else
            {
                bucketOver90 += remaining;
            }
        }

        decimal total = bucket0To30 + bucket31To60 + bucket61To90 + bucketOver90;

        return new ReceivablesAgingResponse(asOf, bucket0To30, bucket31To60, bucket61To90, bucketOver90, total);
    }
}
