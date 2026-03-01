using Finance.Modules.Tenancy.Domain.Tenants;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
}
