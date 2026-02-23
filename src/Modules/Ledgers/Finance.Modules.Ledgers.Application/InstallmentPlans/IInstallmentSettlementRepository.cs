using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans;

public interface IInstallmentSettlementRepository
{
    Task AddAsync(InstallmentSettlement settlement, CancellationToken cancellationToken = default);
}
