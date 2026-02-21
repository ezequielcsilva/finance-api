using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class AlertRepository : IAlertRepository
{
    private readonly LedgerDbContext _dbContext;

    public AlertRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(IEnumerable<Alert> alerts, CancellationToken cancellationToken = default)
    {
        await _dbContext.Alerts.AddRangeAsync(alerts, cancellationToken);
    }

    public async Task DeactivateByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        await _dbContext.Alerts
            .Where(a => a.TenantId == tenantId && a.IsActive)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsActive, false), cancellationToken);
    }

    public async Task<IReadOnlyList<Alert>> GetActiveByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Alerts
            .Where(a => a.TenantId == tenantId && a.IsActive)
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
