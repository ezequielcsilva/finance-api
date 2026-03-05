using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Tenants.UpdateTenant;

public sealed record UpdateTenantCommand(Guid TenantId, string Name) : ICommand;
