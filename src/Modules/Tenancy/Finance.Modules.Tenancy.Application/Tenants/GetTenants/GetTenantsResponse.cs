namespace Finance.Modules.Tenancy.Application.Tenants.GetTenants;

public sealed record GetTenantsResponse(
    IReadOnlyList<TenantDto> Items,
    int TotalCount,
    int Page,
    int PageSize);
