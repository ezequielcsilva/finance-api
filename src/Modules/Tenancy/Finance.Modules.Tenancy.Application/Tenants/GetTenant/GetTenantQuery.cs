using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Tenants.GetTenant;

public sealed record GetTenantQuery(Guid TenantId) : IQuery<TenantDetailDto?>;
