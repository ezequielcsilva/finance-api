using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Plans;

internal sealed class PlanRepository : IPlanRepository
{
    private readonly TenancyDbContext _dbContext;

    public PlanRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Entitlements)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Plan?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Entitlements)
            .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);
    }

    public async Task<IReadOnlyList<Plan>> GetActivePlansAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Where(p => p.IsActive)
            .OrderBy(p => p.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Entitlements)
            .OrderBy(p => p.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Plan plan, PlanEntitlements entitlements, CancellationToken cancellationToken = default)
    {
        await _dbContext.Plans.AddAsync(plan, cancellationToken);
        await _dbContext.PlanEntitlements.AddAsync(entitlements, cancellationToken);
    }
}
