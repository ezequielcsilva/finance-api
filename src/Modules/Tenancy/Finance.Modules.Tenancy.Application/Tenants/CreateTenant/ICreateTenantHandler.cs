using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Tenants.CreateTenant;

public interface ICreateTenantHandler
{
    Task<Result<Guid>> Handle(CreateTenantCommand command, CancellationToken cancellationToken);
}
