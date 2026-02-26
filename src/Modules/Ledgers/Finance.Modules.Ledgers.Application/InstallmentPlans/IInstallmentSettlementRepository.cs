using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans;

public interface IInstallmentSettlementRepository
{
    Task AddAsync(InstallmentSettlement settlement, CancellationToken cancellationToken = default);
    Task<int> CountByPlanAsync(Guid installmentPlanId, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalSettledNetAmountByPlanAsync(Guid installmentPlanId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<int>> GetSettledInstallmentNumbersAsync(Guid installmentPlanId, CancellationToken cancellationToken = default);
    Task<decimal> GetSettledNetAmountByInstallmentAsync(Guid installmentPlanId, int installmentNumber, CancellationToken cancellationToken = default);
}
