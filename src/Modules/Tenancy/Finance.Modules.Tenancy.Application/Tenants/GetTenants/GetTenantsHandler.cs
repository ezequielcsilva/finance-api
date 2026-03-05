using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Tenants.GetTenants;

internal sealed class GetTenantsHandler(ITenantRepository tenantRepository)
    : IQueryHandler<GetTenantsQuery, GetTenantsResponse>
{
    public async Task<Result<GetTenantsResponse>> Handle(
        GetTenantsQuery request,
        CancellationToken cancellationToken)
    {
        int page = Math.Max(1, request.Page);
        int pageSize = Math.Clamp(request.PageSize, 1, 100);
        int skip = (page - 1) * pageSize;

        IReadOnlyList<Domain.Tenants.Tenant> tenants = await tenantRepository.GetAllAsync(skip, pageSize, cancellationToken);
        int totalCount = await tenantRepository.CountAsync(cancellationToken);

        IReadOnlyList<TenantDto> items = tenants
            .Select(t => new TenantDto(t.Id, t.Name, t.CreatedAtUtc))
            .ToList()
            .AsReadOnly();

        return Result.Success(new GetTenantsResponse(items, totalCount, page, pageSize));
    }
}
