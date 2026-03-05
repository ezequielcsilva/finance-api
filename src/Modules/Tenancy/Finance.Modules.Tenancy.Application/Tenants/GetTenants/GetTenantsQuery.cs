using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Tenants.GetTenants;

public sealed record GetTenantsQuery(
    int Page = 1,
    int PageSize = 50) : IQuery<GetTenantsResponse>;
