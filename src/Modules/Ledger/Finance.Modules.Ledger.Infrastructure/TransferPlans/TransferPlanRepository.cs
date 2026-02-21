using Finance.Modules.Ledger.Application.TransferPlans;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.TransferPlans;

internal sealed class TransferPlanRepository : ITransferPlanRepository
{
    private readonly LedgerDbContext _dbContext;

    public TransferPlanRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TransferPlan transferPlan, CancellationToken cancellationToken = default)
    {
        await _dbContext.TransferPlans.AddAsync(transferPlan, cancellationToken);
    }

    public async Task<IReadOnlyList<TransferPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TransferPlans
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.DayOfMonth)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TransferPlan>> GetEnabledByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TransferPlans
            .Where(t => t.TenantId == tenantId && t.IsEnabled)
            .OrderBy(t => t.DayOfMonth)
            .ToListAsync(cancellationToken);
    }
}
