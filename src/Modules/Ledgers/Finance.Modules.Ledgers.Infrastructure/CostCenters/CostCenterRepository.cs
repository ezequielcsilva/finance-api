using Finance.Modules.Ledgers.Application.CostCenters;
using Finance.Modules.Ledgers.Domain.CostCenters;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.CostCenters;

internal sealed class CostCenterRepository : ICostCenterRepository
{
    private readonly LedgerDbContext _dbContext;

    public CostCenterRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CostCenter?> FindByIdAsync(Guid tenantId, Guid costCenterId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CostCenters
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == costCenterId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<CostCenter?> FindByCodeAsync(Guid tenantId, string code, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CostCenters
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Code == code, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<CostCenter>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CostCenters
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task AddAsync(CostCenter costCenter, CancellationToken cancellationToken = default)
    {
        await _dbContext.CostCenters.AddAsync(costCenter, cancellationToken).ConfigureAwait(false);
    }
}
