using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Domain.Goals;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Goals;

internal sealed class GoalRepository : IGoalRepository
{
    private readonly LedgerDbContext _dbContext;

    public GoalRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        await _dbContext.Goals.AddAsync(goal, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Goal?> FindByIdAsync(Guid tenantId, Guid goalId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Goals
            .FirstOrDefaultAsync(g => g.TenantId == tenantId && g.Id == goalId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Goal>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Goals
            .Where(g => g.TenantId == tenantId)
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public void Remove(Goal goal)
    {
        _dbContext.Goals.Remove(goal);
    }
}
