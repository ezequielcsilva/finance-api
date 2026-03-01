#pragma warning disable IDE0007, IDE0008
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Common.Domain;
using BusinessEntity = Finance.Modules.Tenancy.Domain.BusinessEntities.BusinessEntity;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;

public sealed class GetBusinessEntitiesHandler : IQueryHandler<GetBusinessEntitiesQuery, IReadOnlyList<BusinessEntityDto>>
{
    private readonly IBusinessEntityRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetBusinessEntitiesHandler(IBusinessEntityRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<BusinessEntityDto>>> Handle(GetBusinessEntitiesQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        var entities = await _repository.GetAllForTenantAsync(tenantId, cancellationToken);

        var dtos = entities
            .Select(e => new BusinessEntityDto(e.Id, e.Name, e.Document, e.IsActive, e.CreatedAtUtc, e.UpdatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<BusinessEntityDto>>(dtos);
    }
}
