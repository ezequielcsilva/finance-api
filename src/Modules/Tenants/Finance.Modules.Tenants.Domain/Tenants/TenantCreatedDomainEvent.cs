using Finance.Common.Domain;

namespace Finance.Modules.Tenants.Domain.Tenants;

public sealed record TenantCreatedDomainEvent(Guid TenantId, string Name) : DomainEvent;
