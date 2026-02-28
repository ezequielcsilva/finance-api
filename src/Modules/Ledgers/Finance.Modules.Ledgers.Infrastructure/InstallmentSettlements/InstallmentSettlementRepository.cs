using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.InstallmentSettlements;

internal sealed class InstallmentSettlementRepository : IInstallmentSettlementRepository
{
    private readonly LedgerDbContext _dbContext;

    public InstallmentSettlementRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(InstallmentSettlement settlement, CancellationToken cancellationToken = default)
    {
        await _dbContext.InstallmentSettlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> CountByPlanAsync(Guid installmentPlanId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InstallmentSettlements
            .CountAsync(s => s.InstallmentPlanId == installmentPlanId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<decimal> GetTotalSettledNetAmountByPlanAsync(Guid installmentPlanId, CancellationToken cancellationToken = default)
    {
        var total = await _dbContext.InstallmentSettlements
            .Where(s => s.InstallmentPlanId == installmentPlanId)
            .SumAsync(s => s.SettledAmount - s.DiscountAmount, cancellationToken)
            .ConfigureAwait(false);
        return total;
    }

    public async Task<IReadOnlyList<int>> GetSettledInstallmentNumbersAsync(Guid installmentPlanId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InstallmentSettlements
            .Where(s => s.InstallmentPlanId == installmentPlanId && s.InstallmentNumber != null)
            .Select(s => s.InstallmentNumber!.Value)
            .Distinct()
            .OrderBy(n => n)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<decimal> GetSettledNetAmountByInstallmentAsync(Guid installmentPlanId, int installmentNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InstallmentSettlements
            .Where(s => s.InstallmentPlanId == installmentPlanId && s.InstallmentNumber == installmentNumber)
            .SumAsync(s => s.SettledAmount - s.DiscountAmount, cancellationToken)
            .ConfigureAwait(false);
    }
}
