using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.TransferPlans;

internal sealed class TransferPlanRepository : ITransferPlanRepository
{
    private readonly LedgerDbContext _dbContext;

    public TransferPlanRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TransferPlan transferPlan, CancellationToken cancellationToken = default)
    {
        await _dbContext.TransferPlans.AddAsync(transferPlan, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TransferPlan?> FindByIdAsync(Guid tenantId, Guid transferPlanId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TransferPlans
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == transferPlanId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<TransferPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TransferPlans
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.DayOfMonth)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<TransferPlan>> GetEnabledByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TransferPlans
            .Where(t => t.TenantId == tenantId && t.IsEnabled)
            .OrderBy(t => t.DayOfMonth)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public void Remove(TransferPlan transferPlan)
    {
        _dbContext.TransferPlans.Remove(transferPlan);
    }
}
