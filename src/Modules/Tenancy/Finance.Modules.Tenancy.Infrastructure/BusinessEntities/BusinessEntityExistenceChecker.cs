using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Infrastructure.BusinessEntities;

internal sealed class BusinessEntityExistenceChecker : IBusinessEntityExistenceChecker
{
    private readonly IBusinessEntityRepository _repository;

    public BusinessEntityExistenceChecker(IBusinessEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid businessEntityId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.FindByIdAsync(tenantId, businessEntityId, cancellationToken);
        return entity is not null;
    }
}
