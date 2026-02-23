using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans;

public interface IInstallmentSettlementRepository
{
    Task AddAsync(InstallmentSettlement settlement, CancellationToken cancellationToken = default);
    Task<int> CountByPlanAsync(Guid installmentPlanId, CancellationToken cancellationToken = default);
}
