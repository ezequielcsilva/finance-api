using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Tenants.CreateTenant;

public sealed record CreateTenantCommand(string Name) : ICommand<Guid>;
