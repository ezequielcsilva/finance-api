using Finance.Modules.Ledgers.Domain.CostCenters;

namespace Finance.Modules.Ledgers.Application.CostCenters;

public interface ICostCenterRepository
{
    Task<CostCenter?> FindByIdAsync(Guid tenantId, Guid costCenterId, CancellationToken cancellationToken = default);

    Task<CostCenter?> FindByCodeAsync(Guid tenantId, string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CostCenter>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task AddAsync(CostCenter costCenter, CancellationToken cancellationToken = default);
}
