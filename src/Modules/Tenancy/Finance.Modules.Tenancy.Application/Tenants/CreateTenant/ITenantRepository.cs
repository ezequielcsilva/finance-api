using Finance.Modules.Tenancy.Domain;

namespace Finance.Modules.Tenancy.Application.Tenants.CreateTenant;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
}
