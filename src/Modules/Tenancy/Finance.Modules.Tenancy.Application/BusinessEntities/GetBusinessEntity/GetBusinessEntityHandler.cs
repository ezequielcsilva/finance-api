using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;
using Finance.Modules.Tenancy.Domain.BusinessEntities;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntity;

internal sealed class GetBusinessEntityHandler(
    IBusinessEntityRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetBusinessEntityQuery, BusinessEntityDto?>
{
    public async Task<Result<BusinessEntityDto?>> Handle(GetBusinessEntityQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        BusinessEntity? entity = await repository.FindByIdAsync(tenantId, request.BusinessEntityId, cancellationToken);

        if (entity is null)
        {
            return Result.Success<BusinessEntityDto?>(null);
        }

        BusinessEntityDto dto = new(
            entity.Id,
            entity.Name,
            entity.Document,
            entity.IsActive,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc);

        return Result.Success<BusinessEntityDto?>(dto);
    }
}
