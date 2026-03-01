using Finance.Modules.Tenancy.Domain.BusinessEntities;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface IBusinessEntityRepository
{
    Task AddAsync(BusinessEntity entity, CancellationToken cancellationToken = default);
    Task<BusinessEntity?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BusinessEntity>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
