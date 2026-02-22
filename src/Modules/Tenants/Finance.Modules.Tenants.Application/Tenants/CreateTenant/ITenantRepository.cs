using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Tenants.CreateTenant;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
}
