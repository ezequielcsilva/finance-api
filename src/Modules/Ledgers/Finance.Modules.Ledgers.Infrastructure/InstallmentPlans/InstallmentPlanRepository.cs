using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.InstallmentPlans;

internal sealed class InstallmentPlanRepository : IInstallmentPlanRepository
{
    private readonly LedgerDbContext _dbContext;

    public InstallmentPlanRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(InstallmentPlan installmentPlan, CancellationToken cancellationToken = default)
    {
        await _dbContext.InstallmentPlans.AddAsync(installmentPlan, cancellationToken).ConfigureAwait(false);
    }

    public async Task<InstallmentPlan?> FindByIdAsync(Guid tenantId, Guid installmentPlanId, CancellationToken cancellationToken = default)
    {
        // IgnoreQueryFilters: o tenant já é passado explicitamente; evita que o filtro global
        // (que depende de ICurrentTenant no escopo) falhe quando o contexto é processado fora do HTTP (ex.: inbox).
        return await _dbContext.InstallmentPlans
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == installmentPlanId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<InstallmentPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InstallmentPlans
            .Where(p => p.TenantId == tenantId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
